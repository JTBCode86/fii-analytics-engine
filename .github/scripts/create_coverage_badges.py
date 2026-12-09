import glob
import json
import sys
from pathlib import Path

from check_coverage import check_coverage


def create_badges(reports: Path, destination: Path) -> None:
    badges = [
        ("dotnet", "cobertura .NET", "dotnet/**/coverage.cobertura.xml"),
        ("python", "cobertura Python", "python/coverage-python.xml"),
        ("frontend", "cobertura front-end", "frontend/cobertura-coverage.xml"),
    ]
    values = []
    for filename, label, pattern in badges:
        matches = glob.glob(str(reports / pattern), recursive=True)
        if len(matches) != 1:
            raise ValueError(f"{label}: esperado um relatório, encontrados {len(matches)}.")
        covered, total = check_coverage(Path(matches[0]))
        values.append((filename, {
            "schemaVersion": 1,
            "label": label,
            "message": f"{covered / total * 100:.2f}%",
            "color": "brightgreen",
        }))
    destination.mkdir(parents=True, exist_ok=True)
    for filename, badge in values:
        (destination / f"{filename}.json").write_text(
            json.dumps(badge, ensure_ascii=False) + "\n", encoding="utf-8"
        )


if __name__ == "__main__":
    if len(sys.argv) != 3:
        raise SystemExit("Uso: python create_coverage_badges.py <relatórios> <destino>")
    create_badges(Path(sys.argv[1]), Path(sys.argv[2]))
