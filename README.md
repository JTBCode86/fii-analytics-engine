# FII Analytics Engine

[![CI](https://github.com/JTBCode86/fii-analytics-engine/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/JTBCode86/fii-analytics-engine/actions/workflows/ci.yml)
[![Cobertura .NET](https://img.shields.io/endpoint?url=https%3A%2F%2Fraw.githubusercontent.com%2FJTBCode86%2Ffii-analytics-engine%2Fbadges%2Fcoverage%2Fdotnet.json)](https://github.com/JTBCode86/fii-analytics-engine/actions/workflows/ci.yml)
[![Cobertura Python](https://img.shields.io/endpoint?url=https%3A%2F%2Fraw.githubusercontent.com%2FJTBCode86%2Ffii-analytics-engine%2Fbadges%2Fcoverage%2Fpython.json)](https://github.com/JTBCode86/fii-analytics-engine/actions/workflows/ci.yml)
[![Cobertura front-end](https://img.shields.io/endpoint?url=https%3A%2F%2Fraw.githubusercontent.com%2FJTBCode86%2Ffii-analytics-engine%2Fbadges%2Fcoverage%2Ffrontend.json)](https://github.com/JTBCode86/fii-analytics-engine/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/JTBCode86/fii-analytics-engine?include_prereleases)](https://github.com/JTBCode86/fii-analytics-engine/releases)

<a id="descrição"></a>
## 📝 Descrição

Uma aplicação didática para importar e acompanhar carteiras de fundos imobiliários (FIIs), com interface React, API .NET e processamento orientado a eventos.

> **Uso local e educacional.** A API não possui autenticação ou autorização e não deve ser exposta a redes ou usuários não confiáveis. As informações apresentadas não constituem recomendação de investimento.

<a id="índice"></a>
## 🧭 Índice

- 📝 [Descrição](#descrição)
- 📌 [Visão geral](#visão-geral)
- 🛠️ [Tecnologias e estrutura](#tecnologias-e-estrutura)
  - [Estrutura do repositório](#estrutura-do-repositório)
- 🖥️ [Interface e demonstrações](#interface)
- 🚀 [Execução local](#execução-local)
  - [Pré-requisitos](#pré-requisitos)
- 🏗️ [Arquitetura e fluxo de dados](#arquitetura-e-fluxo-de-dados)
  - [Trade-offs de arquitetura](#trade-offs-de-arquitetura)
- 📄 [Formato da carteira](#formato-da-carteira)
- 📈 [Estimativa de proventos](#estimativa-de-proventos)
- 🔌 [API](#api)
- 🔍 [Observabilidade e operação](#observabilidade-e-operação)
- 🧪 [Testes e build](#testes-e-build)
- 📦 [Releases e pacotes](#releases-e-pacotes)
- ⚠️ [Falhas e limitações](#falhas-e-limitações)
- 🗺️ [Próximos passos](#próximos-passos)
- 🤝 [Contribuições](#contribuições)
- 🤖 [Uso de inteligência artificial](#uso-de-inteligência-artificial)
- 👨‍💻 [Autor](#autor)

<a id="visão-geral"></a>
## 📌 Visão geral

- **Carteira:** importação de CSV, consolidação de ativos, preço médio, rentabilidade e distribuição.
- **Dados de mercado:** coleta de cotações e indicadores do Status Invest, com atualização por fila e agendamento.
- **Proventos:** estimativa bruta baseada no dividend yield histórico de 12 meses.
- **Observabilidade:** histórico de importações por usuário e contagens aproximadas das filas e DLQs.
- **Arquitetura:** API .NET, Lambdas Python e serviços AWS simulados localmente pelo LocalStack.

<a id="tecnologias-e-estrutura"></a>
## 🛠️ Tecnologias e estrutura

| Camada | Tecnologias |
| --- | --- |
| Interface | React, TypeScript, Vite |
| API e aplicação | C# e .NET |
| Processamento e scraping | Python, pandas, Requests, BeautifulSoup |
| Serviços e infraestrutura local | S3, SQS, Lambda, DynamoDB, EventBridge, LocalStack e Docker Compose |
| Testes | Testcontainers, xUnit, unittest e Vitest |

### Estrutura do repositório

```text
examples/                               Exemplos, capturas e animações
src/FiiAnalyticsSolution/
├── frontend/                           Interface web
├── localstack-init/                    Provisionamento dos recursos locais
├── serverless/                         Lambdas e testes Python
├── src/
│   ├── FiiAnalytics.API/               API HTTP
│   ├── FiiAnalytics.Application/       Casos de uso, consultas e DTOs
│   ├── FiiAnalytics.Domain/            Domínio e contratos
│   ├── FiiAnalytics.Infrastructure/    Repositórios e integrações AWS
│   └── tests/                          Testes .NET
└── docker-compose.yml                  Serviços locais
```

Mantenha os scripts e arquivos de configuração em UTF-8 e, para execução em contêineres Linux, com finais de linha LF.

<a id="interface"></a>
## 🖥️ Interface

![Painel com carteira fictícia, estimativa de proventos e instruções para o CSV](examples/painel-carteira-atual.png)

*A captura contém carteira, valores e cotações fictícios. A aplicação consulta a API e não possui modo de demonstração.*

### Demonstrações

As animações usam dados e respostas simulados; nenhuma carteira é importada de fato.

<details>
<summary>Importar e consultar uma carteira</summary>

Informe o ID, prepare e envie o CSV, acompanhe o processamento e consulte a carteira com o mesmo ID.

![Demonstração de importação e consulta de uma carteira fictícia](examples/demo-carteira.gif)

</details>

<details>
<summary>Consultar a observabilidade</summary>

Informe o ID e selecione **Atualizar** para consultar as filas compartilhadas e o histórico de importações do usuário.

![Demonstração da página de observabilidade com dados fictícios](examples/demo-observabilidade.gif)

</details>

<a id="execução-local"></a>
## 🚀 Execução local

Os comandos abaixo usam PowerShell a partir da raiz do repositório.

### Pré-requisitos

| Ferramenta | Uso |
| --- | --- |
| Docker e Docker Compose | API, LocalStack e empacotamento das Lambdas |
| Node.js e npm | Interface: Node.js 22.22.2+ na linha 22, 24.15.0+ na linha 24, ou versão 26 ou posterior |
| SDK .NET 10 | Execução dos testes .NET localmente |
| Python 3.13 | Execução dos testes das Lambdas localmente |
| AWS CLI | Opcional, para inspecionar recursos do LocalStack a partir da máquina |

O Docker Desktop, ou o serviço Docker equivalente, deve estar em execução. O primeiro provisionamento precisa baixar imagens e instalar dependências das Lambdas.

### 1. Inicie a API e a infraestrutura

```powershell
docker compose -f .\src\FiiAnalyticsSolution\docker-compose.yml up -d
```

O Compose empacota as Lambdas, inicia o LocalStack e constrói a API. Acompanhe o provisionamento:

```powershell
docker logs -f fiianalytics_localstack
```

Aguarde a mensagem `PROVISIONAMENTO CONCLUÍDO COM SUCESSO`. O script espera cada Lambda ficar ativa antes de configurar os gatilhos; se uma delas falhar ou não ficar ativa no prazo, o provisionamento é interrompido e o erro aparece nos logs. A API estará disponível em `http://localhost:5000`; no ambiente de desenvolvimento, o Swagger está em `http://localhost:5000/swagger`.

### 2. Inicie a interface

Em outro terminal, a partir da raiz do repositório:

```powershell
cd .\src\FiiAnalyticsSolution\frontend
npm ci
npm run dev
```

Abra o endereço informado pelo Vite, normalmente `http://127.0.0.1:5173`. Informe um ID de usuário, selecione um CSV e envie a carteira. A interface acompanha o status da importação; após a conclusão, selecione **Consultar** para carregar a carteira. As cotações ainda podem estar em atualização.

O servidor de desenvolvimento encaminha `/api` para `http://127.0.0.1:5000`. Para outra porta, defina, por exemplo, `$env:API_PROXY_TARGET="http://127.0.0.1:5116"` antes de iniciar o Vite. O build estático precisa ser servido na mesma origem da API ou por um proxy que encaminhe `/api`.

<a id="arquitetura-e-fluxo-de-dados"></a>
## 🏗️ Arquitetura e fluxo de dados

![Animação do fluxo de importação, processamento, atualização de cotações e agendamento](examples/arquitetura-animada.gif)

1. A interface envia o CSV à API, que salva o arquivo no S3 e publica uma mensagem na fila de importação.
2. A Lambda de processamento lê o CSV, consolida os ativos, enfileira solicitações para o scraper e ativa a nova versão da carteira no DynamoDB.
3. A Lambda de scraping consulta o Status Invest e atualiza os indicadores. O EventBridge também a aciona a cada 24 horas para uma varredura periódica.
4. A API consulta a carteira, os indicadores e o status de importação para atender à interface.

### Diagrama da arquitetura

```mermaid
graph TD
    U["Interface React"] -->|"Consulta e envio de CSV"| A
    subgraph LocalStack ["LocalStack / Cloud AWS"]
        A["API (.NET)"] -->|"Salva CSV"| B["Amazon S3"]
        A -->|"Publica importação"| I["SQS de importação"]
        I -->|"Aciona"| C["processar-carteira-lambda"]
        C -->|"Lê CSV"| B
        C -->|"Ativa carteira"| D[("DynamoDB")]
        C -->|"Enfileira ativos"| G["SQS scraper"]
        G -->|"Aciona"| F["scraper-ativos-lambda"]
        E["AWS EventBridge"] -->|"Agendamento"| F
        F -->|"Atualiza indicadores"| D
        A -->|"Consulta carteira e status"| D
    end
    F -->|"Consulta dados de mercado"| H["Portal Status Invest"]
```

O script de provisionamento configura o ambiente LocalStack. Uma implantação na AWS requer configuração e infraestrutura apropriadas para aquele ambiente.

### Trade-offs de arquitetura

| Decisão | Benefício | Compromisso |
| --- | --- | --- |
| Importação assíncrona com SQS e Lambdas | Desacopla o envio do processamento e permite novas tentativas. | O resultado não é imediato; é necessário acompanhar o status e tratar falhas, duplicações e DLQs. O upload ao S3 e a publicação na fila não formam uma transação única. |
| Carteiras versionadas no DynamoDB | A carteira anterior continua ativa até a nova ser salva, e uma importação antiga não substitui uma mais recente. | Snapshots históricos ocupam espaço e exigem uma política de limpeza. |
| Scraping de indicadores e atualização agendada | Permite consultar dados de mercado sem exigir uma atualização síncrona em cada consulta. | Depende da disponibilidade e da estrutura do site externo; dados podem ficar desatualizados, e a varredura da tabela pode incluir ativos históricos. |
| LocalStack e Docker para desenvolvimento | Permitem experimentar o fluxo de serviços AWS localmente, sem provisioná-los na nuvem. | A execução exige Docker e recursos locais; o ambiente simulado não substitui a validação de uma implantação AWS. |
| API .NET e Lambdas Python | Separa a interface HTTP dos processamentos de importação e scraping. | Exige manter duas plataformas, dependências e processos de build e teste. |
| Ambiente local sem autenticação | Simplifica a execução e o aprendizado. | A API não deve ser exposta a redes ou usuários não confiáveis; uma implantação real precisa de autenticação e autorização. |

<a id="formato-da-carteira"></a>
## 📄 Formato da carteira

Utilize um arquivo CSV em UTF-8, separado por vírgulas. O exemplo [carteira-ficticia.csv](examples/carteira-ficticia.csv) também pode ser baixado pelo cartão de importação.

```csv
Ticker,Quantidade,PrecoCompra,TotalProventos
HGLG11,5,160.25,8.50
XPLG11,10,102.10,12.00
```

| Coluna | Formato |
| --- | --- |
| `Ticker` | Código do FII |
| `Quantidade` | Inteiro positivo |
| `PrecoCompra` | Preço de compra não negativo; `PrecoMedio` também é aceito |
| `TotalProventos` | Total de proventos da posição |

Use ponto nos valores decimais. Linhas do mesmo ticker são consolidadas com preço médio ponderado, calculado em decimal e armazenado com seis casas.

**Cada importação substitui a carteira inteira.** A versão anterior permanece ativa até a nova ser salva, e uma solicitação mais antiga não sobrescreve uma mais recente. Os snapshots históricos permanecem no DynamoDB e exigem uma política de limpeza caso o projeto cresça.

<a id="estimativa-de-proventos"></a>
## 📈 Estimativa de proventos

Para cada ativo, o painel calcula:

```text
estimativa anual bruta = quantidade × cotação × dividend yield ÷ 100
média mensal = estimativa anual ÷ 12
```

O dividend yield utilizado é o indicador histórico de 12 meses informado pelo Status Invest. O cálculo usa decimais antes do arredondamento; os totais e os valores por ativo são arredondados separadamente.

A estimativa é ilustrativa: não prevê datas, não garante pagamentos e não considera impostos, reinvestimento ou alterações na carteira. Os proventos podem variar ou não ocorrer. Se o yield de algum ativo estiver ausente ou inválido, a estimativa total fica indisponível. A data dos dados aparece por ativo e pode estar ausente em registros antigos.

<a id="api"></a>
## 🔌 API

O Swagger está disponível em `http://localhost:5000/swagger` quando a API é executada em desenvolvimento.

| Método | Endpoint | Uso |
| --- | --- | --- |
| `POST` | `/api/v1/carteira/importar` | Envia o arquivo no campo `file` e requer `X-Usuario-Id` |
| `GET` | `/api/v1/carteira/importacoes/{importacaoId}` | Consulta o status com o mesmo cabeçalho `X-Usuario-Id` |
| `GET` | `/api/v1/carteira/rentabilidade/{usuarioId}` | Consulta a carteira e seus indicadores |
| `GET` | `/api/v1/carteira/ativo/{ticker}` | Consulta um ativo usando `X-Usuario-Id` |
| `GET` | `/api/v1/observabilidade` | Consulta importações e filas usando `X-Usuario-Id` |

Para testar pelo Swagger, execute o `POST` com um ID e um CSV. A API retorna `202 Accepted`, `s3Key` e `importacaoId`; consulte o status com o mesmo ID. Os estados são `PENDENTE`, `PROCESSANDO`, `RETENTANDO`, `CONCLUIDO`, `FALHOU` e `SUPERADA`.

Os valores monetários serializados usam duas casas decimais; rentabilidade e performance usam quatro casas. Na consulta da carteira, `cotacaoAtualizadaEm` informa a última atualização dos dados de mercado e pode ser `null`.

<a id="observabilidade-e-operação"></a>
## 🔍 Observabilidade e operação

Na página **Observabilidade**, informe o ID e selecione **Atualizar**. São exibidas até 20 importações do usuário, ordenadas pela última atualização, e as contagens das filas de importação e scraping, incluindo suas DLQs.

As filas são compartilhadas por todos os usuários. As contagens são aproximadas, podem demorar a refletir alterações e não são atualizadas automaticamente. Em caso de indisponibilidade do DynamoDB ou SQS, a consulta apresenta erro. A busca percorre o histórico do usuário; para grandes volumes, seria necessário um índice apropriado. Esta visão local não substitui logs, alertas ou uma plataforma de métricas.

Para inspecionar os recursos provisionados:

```powershell
docker logs fiianalytics_localstack --tail 20
docker exec -it fiianalytics_localstack awslocal s3 ls
docker exec -it fiianalytics_localstack awslocal sqs list-queues
docker exec -it fiianalytics_localstack awslocal dynamodb list-tables
docker exec -it fiianalytics_localstack awslocal lambda list-functions
```

Com AWS CLI configurada para o ambiente local, também é possível consultar a tabela:

```powershell
aws --endpoint-url=http://localhost:4566 dynamodb scan --table-name FiiAnalyticsDb
```

Os controles e estados são armazenados sob `USER#{id}`; os ativos ficam no snapshot da importação ativa.

<a id="testes-e-build"></a>
## 🧪 Testes e build

O GitHub Actions executa testes .NET, testes Python com transações no LocalStack e build e testes do front-end.
Os relatórios de cobertura de cada camada são publicados como artefatos da execução do CI. O CI exige pelo menos 95% de linhas em cada camada (.NET, incluindo a API, Python e front-end), sem arredondar a contagem para aprovar o limite. Os selos exibem os percentuais da última publicação a partir de uma execução bem-sucedida na `main`, armazenados na branch `badges`; podem demorar a refletir uma nova execução por causa do cache.

Na execução do CI da `main` em 9 de dezembro de 2026, a cobertura foi de **96,13% em .NET**, **98,34% em Python** e **97,00% no front-end**. Os selos no início deste README mostram os percentuais publicados mais recentemente.

Para medir a cobertura localmente, use `dotnet test` com `--collect "XPlat Code Coverage"`, instale as dependências de teste Python em `serverless/tests/requirements.txt` e execute `python -m coverage run --source=src/FiiAnalyticsSolution/serverless/lambdas -m unittest discover -s src/FiiAnalyticsSolution/serverless/tests` seguido de `python -m coverage report -m`. No front-end, execute `npm test -- --coverage`. Os percentuais não são diretamente comparáveis entre ferramentas.

### .NET

Na raiz do repositório, para executar os testes que não dependem de infraestrutura externa:

```powershell
dotnet test .\src\FiiAnalyticsSolution\src\FiiAnalyticsSolution.sln --filter "Category!=Integration"
```

Para a suíte completa, incluindo os testes de integração com Testcontainers, inicie o Docker e execute:

```powershell
dotnet test .\src\FiiAnalyticsSolution\src\FiiAnalyticsSolution.sln
```

Na primeira execução, o download das imagens pode aumentar o tempo dos testes. Em caso de falha, verifique o serviço e as permissões do Docker, a disponibilidade do socket e os recursos de memória; no Linux/WSL, verifique também a permissão de acesso ao socket.

### Lambdas Python

Na raiz do repositório, com Python 3.13:

```powershell
py -3.13 -m venv .venv
.\.venv\Scripts\Activate.ps1
python -m pip install -r .\src\FiiAnalyticsSolution\serverless\lambdas\processar_carteira\requirements.txt -r .\src\FiiAnalyticsSolution\serverless\lambdas\scraper_ativos\requirements.txt
python -m unittest discover -s .\src\FiiAnalyticsSolution\serverless\tests -v
```

Para incluir o teste de transações Python, inicie um LocalStack com DynamoDB e defina `$env:FII_TEST_DYNAMODB_ENDPOINT` com seu endereço antes do último comando. O teste cria e remove uma tabela própria.

### Front-end

Na pasta `src/FiiAnalyticsSolution/frontend`, após `npm ci`:

```powershell
npm run build
npm test
```

<a id="releases-e-pacotes"></a>
## 📦 Releases e pacotes

Após o merge e a aprovação do CI, uma tag no formato `v1.2.3` dispara testes e, se aprovados, publica uma release no GitHub. Tags como `v1.2.3-rc.1` geram pré-releases. A publicação requer permissão de escrita no repositório.

A release contém `fii-api.zip` (API para execução com runtime .NET 10), `fii-frontend.zip` (arquivos estáticos), `processar_carteira.zip`, `scraper_ativos.zip` (Lambdas Python 3.13 para Linux x86_64) e `SHA256SUMS.txt`. A interface precisa da mesma origem da API ou de um proxy para `/api`; as Lambdas e a API também dependem dos serviços e configurações descritos neste README. Para verificar os arquivos ZIP baixados, execute `sha256sum -c SHA256SUMS.txt` na pasta que os contém.

Para implantar uma Lambda na AWS, use o upload via S3 quando o ZIP ultrapassar o limite de envio direto. Os pacotes não provisionam a infraestrutura AWS.

### Imagem da API no GitHub Container Registry

Após uma release bem-sucedida, o workflow `Package API` valida a tag, constrói e testa a imagem da API e a publica no GHCR com a mesma versão. Uma release já publicada também pode ser empacotada pelo acionamento manual do workflow, desde que sua execução de release tenha sido bem-sucedida no mesmo commit.

```powershell
docker pull ghcr.io/jtbcode86/fii-analytics-engine-api:v0.1.0
```

O acesso depende da visibilidade e das permissões do pacote no GitHub; pacotes privados exigem autenticação. A imagem contém apenas a API e depende dos serviços e configurações descritos neste README. Ela não inclui a interface nem as Lambdas e não está pronta para exposição em produção.

<a id="falhas-e-limitações"></a>
## ⚠️ Falhas e limitações

- As filas tentam novamente mensagens malsucedidas e, após cinco recebimentos, encaminham-nas para `fii-importacao-dlq` ou `scraper-dlq`. Investigue antes de reenviar: o processamento pode ocorrer mais de uma vez.
- As políticas de DLQ são configuradas no provisionamento de novos ambientes. Em instalações existentes, atualize as filas sem apagar os dados.
- Se o scraping falhar ou retornar indicadores inválidos, os últimos metadados válidos são preservados. Sem cotação válida, a API retorna HTTP `503` nas consultas de carteira e ativo.
- Se o upload ao S3 for bem-sucedido e o envio à fila falhar, a API retorna erro, mas o arquivo pode permanecer no bucket e precisar de limpeza.
- `CONCLUIDO` indica que a carteira foi salva, não que todas as cotações foram atualizadas. Falhas tratadas na última tentativa são marcadas como `FALHOU`.
- Interrupções abruptas, timeout ou indisponibilidade do DynamoDB podem deixar um status em processamento. Verifique logs e DLQ e reimporte se necessário. A interface avisa quando o status fica sem atualização por mais de sete minutos.
- Mensagens de importação anteriores à inclusão do identificador não são compatíveis com o processador atual. Processe ou remova-as com cuidado antes da atualização; para mensagens já na DLQ, reimporte os arquivos.
- A varredura periódica pode encontrar tickers de snapshots históricos e gerar atualizações desnecessárias, sem alterar a carteira ativa.

<a id="próximos-passos"></a>
## 🗺️ Próximos passos

Manter pelo menos 95% de cobertura de linhas em cada camada e continuar ampliando os testes de comportamentos relevantes. A cobertura não substitui testes de integração nem garante ausência de falhas.

### Possível implantação em produção

Antes de disponibilizar a aplicação a usuários ou redes não confiáveis, seria necessário planejar e implementar, entre outras medidas:

1. **Segurança e acesso:** implementar autenticação e autorização por usuário, validar a propriedade das carteiras e limitar requisições e uploads. Usar HTTPS, permissões IAM mínimas e gerenciamento seguro de segredos.
2. **Infraestrutura AWS:** definir e provisionar os recursos como código, separar ambientes, configurar rede, domínios e proxy da API, e substituir as configurações específicas do LocalStack pelas do ambiente de destino.
3. **Proteção de dados:** definir criptografia, retenção e exclusão de dados e snapshots, backups e recuperação, além de avaliar requisitos de privacidade e legislação aplicável.
4. **Confiabilidade:** tratar falhas entre upload e publicação na fila, garantir processamento idempotente, recuperar importações paradas e estabelecer procedimentos para monitorar e reprocessar DLQs.
5. **Observabilidade e operação:** centralizar logs e métricas, configurar alertas para erros, filas e dados desatualizados, e documentar resposta a incidentes e recuperação.
6. **Validação e entrega:** testar o fluxo completo em um ambiente AWS de homologação, incluindo segurança, carga e recuperação; automatizar implantação e rollback e validar os pacotes da release.
7. **Custos e dados de mercado:** definir orçamento e alertas de custo, avaliar escalabilidade e limites dos serviços, e verificar disponibilidade, licenças e termos de uso da fonte de dados.

Esses itens são um roteiro inicial, não uma garantia de prontidão para produção.

<a id="contribuições"></a>
## 🤝 Contribuições

Sugestões, issues e pull requests são bem-vindos.

<a id="uso-de-inteligência-artificial"></a>
## 🤖 Uso de inteligência artificial

O GitHub Copilot foi utilizado como apoio ao desenvolvimento, aos testes e à documentação, com revisão humana.

<a id="autor"></a>
## 👨‍💻 Autor

Desenvolvido por [Jean Barbosa](https://github.com/JTBCode86).
