import glob
import sys
import xml.etree.ElementTree as ET
from pathlib import Path


def check_coverage(report: Path) -> tuple[int, int]:
    root = ET.parse(report).getroot()
    if root.tag != "coverage":
        raise ValueError("O arquivo não é um relatório Cobertura.")
    covered = int(root.attrib["lines-covered"])
    total = int(root.attrib["lines-valid"])
    if total <= 0 or covered < 0 or covered > total:
        raise ValueError("O relatório contém contagens de linhas inválidas.")
    if covered * 100 < total * 95:
        raise ValueError(f"Cobertura abaixo de 95%: {covered}/{total} linhas ({covered / total * 100:.2f}%).")
    return covered, total


def main() -> None:
    if len(sys.argv) != 2:
        raise SystemExit("Uso: python check_coverage.py <caminho-ou-padrão-do-relatório>")
    reports = glob.glob(sys.argv[1])
    if len(reports) != 1:
        raise SystemExit(f"Esperado exatamente um relatório Cobertura; encontrados {len(reports)}.")
    try:
        covered, total = check_coverage(Path(reports[0]))
    except (OSError, ET.ParseError, KeyError, ValueError) as exc:
        raise SystemExit(f"Não foi possível validar a cobertura: {exc}") from exc
    print(f"Cobertura aprovada: {covered}/{total} linhas ({covered / total * 100:.2f}%).")


if __name__ == "__main__":
    main()
