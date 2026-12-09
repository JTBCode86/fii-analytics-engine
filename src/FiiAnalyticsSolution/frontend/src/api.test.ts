import { afterEach, expect, it, vi } from 'vitest'
import { importarCarteira, obterCarteira, obterObservabilidade, obterStatusImportacao } from './api'

afterEach(() => {
  vi.unstubAllGlobals()
})

it('rejeita valores inválidos retornados pela API em vez de mostrar zero', async () => {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(JSON.stringify({
    rentabilidadeGlobal: '0',
    totalInvestido: '100',
    valorAtual: 'não disponível',
    totalProventos: '0',
    ativos: [],
    estimativaProventos: null,
  }), { status: 200 })))

  await expect(obterCarteira('123')).rejects.toThrow('valor financeiro inválido')
})

const ativo = {
  ticker: 'HGLG11', quantidade: 1, precoMedio: '100', cotacaoAtual: '110', pvp: '1',
  dividendYield: '10', performance: '0.1', cotacaoAtualizadaEm: '2026-01-10T12:00:00Z',
}
const carteira = {
  rentabilidadeGlobal: '0.1', totalInvestido: '100', valorAtual: '110', totalProventos: '0',
  ativos: [ativo], estimativaProventos: null,
}

function responder(body: unknown, status = 200) {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(JSON.stringify(body), { status })))
}

it.each([
  [null, 'formato inesperado'],
  [{ ...carteira, ativos: null }, 'lista de ativos inválida'],
  [{ ...carteira, ativos: [{ ...ativo, ticker: '' }] }, 'ticker inválido'],
  [{ ...carteira, ativos: [{ ...ativo, quantidade: -1 }] }, 'quantidade inválida'],
  [{ ...carteira, ativos: [{ ...ativo, cotacaoAtualizadaEm: 'inválida' }] }, 'data de cotação inválida'],
  [{ ...carteira, ativos: [{ ticker: 'HGLG11', quantidade: 1 }] }, 'não informou o dividend yield'],
  [{ ...carteira, estimativaProventos: { ativos: null } }, 'estimativa de proventos inválida'],
  [{ ...carteira, estimativaProventos: { anual: '1', mediaMensal: '0.1', ativos: [{ ticker: '' }] } }, 'ticker de estimativa inválido'],
])('rejeita dados inválidos da carteira: %s', async (dados, erro) => {
  responder(dados)
  await expect(obterCarteira('123')).rejects.toThrow(erro)
})

it('rejeita carteira sem estimativa de proventos explícita', async () => {
  const { estimativaProventos: _, ...semEstimativa } = carteira
  responder(semEstimativa)
  await expect(obterCarteira('123')).rejects.toThrow('não informou a estimativa de proventos')
})

it('informa falha de conexão e JSON inválido', async () => {
  vi.stubGlobal('fetch', vi.fn().mockRejectedValueOnce(new TypeError('network')))
  await expect(obterCarteira('123')).rejects.toThrow('Não foi possível conectar à API')
  vi.stubGlobal('fetch', vi.fn().mockResolvedValueOnce(new Response('não é JSON', { status: 200 })))
  await expect(obterCarteira('123')).rejects.toThrow('resposta inválida')
  vi.stubGlobal('fetch', vi.fn().mockResolvedValueOnce(new Response('erro não JSON', { status: 502 })))
  await expect(obterCarteira('123')).rejects.toThrow('HTTP 502')
})

it('rejeita importação malsucedida ou sem identificador válido', async () => {
  const arquivo = new File(['csv'], 'carteira.csv')
  responder({ sucesso: false, mensagem: 'Arquivo recusado' })
  await expect(importarCarteira('123', arquivo)).rejects.toThrow('Arquivo recusado')
  responder({ sucesso: true, importacaoId: 'inválido' })
  await expect(importarCarteira('123', arquivo)).rejects.toThrow('identificador de importação válido')
})

it('rejeita estado inválido ou identificador divergente na consulta da importação', async () => {
  const id = 'bcecb77e-3c45-4fd8-8580-1e5d8a6e31b8'
  responder({ importacaoId: id, status: 'DESCONHECIDO', atualizadoEm: '2026-01-10T12:00:00Z' })
  await expect(obterStatusImportacao('123', id)).rejects.toThrow('estado de importação inválido')
  responder({ importacaoId: 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', status: 'PENDENTE', atualizadoEm: '2026-01-10T12:00:00Z' })
  await expect(obterStatusImportacao('123', id)).rejects.toThrow('identificador de importação inválido')
})

it.each([
  [{ consultadoEm: 'inválida', importacoes: [], filas: [] }, 'dados operacionais inválidos'],
  [{ consultadoEm: '2026-01-10T12:00:00Z', importacoes: [], filas: [{ nome: '' }] }, 'dados de fila inválidos'],
  [{ consultadoEm: '2026-01-10T12:00:00Z', importacoes: [], filas: [{ nome: 'fila', disponiveis: -1 }] }, 'dados de fila inválidos'],
])('rejeita dados operacionais inválidos: %s', async (dados, erro) => {
  responder(dados)
  await expect(obterObservabilidade('123')).rejects.toThrow(erro)
})
