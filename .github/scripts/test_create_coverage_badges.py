import json
import tempfile
import unittest
from pathlib import Path

from create_coverage_badges import create_badges


class CoverageBadgeTests(unittest.TestCase):
    def setUp(self):
        self.directory = tempfile.TemporaryDirectory()
        self.addCleanup(self.directory.cleanup)
        self.root = Path(self.directory.name)
        self.reports = self.root / "reports"
        self.output = self.root / "badges"

    def report(self, name, covered, total):
        path = self.reports / name
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(f'<coverage lines-covered="{covered}" lines-valid="{total}"/>', encoding="utf-8")

    def test_badges_use_each_report(self):
        self.report("dotnet/id/coverage.cobertura.xml", 670, 697)
        self.report("python/coverage-python.xml", 178, 181)
        self.report("frontend/cobertura-coverage.xml", 194, 200)

        create_badges(self.reports, self.output)

        for name, value in [("dotnet", "96.13%"), ("python", "98.34%"), ("frontend", "97.00%")]:
            with self.subTest(name=name):
                badge = json.loads((self.output / f"{name}.json").read_text(encoding="utf-8"))
                self.assertEqual(value, badge["message"])
                self.assertEqual(1, badge["schemaVersion"])

    def test_missing_report_is_rejected_without_writing(self):
        with self.assertRaisesRegex(ValueError, "encontrados 0"):
            create_badges(self.reports, self.output)
        self.assertFalse(self.output.exists())

    def test_ambiguous_reports_are_rejected_without_writing(self):
        self.report("dotnet/a/coverage.cobertura.xml", 19, 20)
        self.report("dotnet/b/coverage.cobertura.xml", 19, 20)
        with self.assertRaisesRegex(ValueError, "encontrados 2"):
            create_badges(self.reports, self.output)
        self.assertFalse(self.output.exists())

    def test_report_below_threshold_does_not_publish_any_badge(self):
        self.report("dotnet/id/coverage.cobertura.xml", 19, 20)
        self.report("python/coverage-python.xml", 18, 20)
        self.report("frontend/cobertura-coverage.xml", 19, 20)
        with self.assertRaisesRegex(ValueError, "abaixo de 95%"):
            create_badges(self.reports, self.output)
        self.assertFalse(self.output.exists())


if __name__ == "__main__":
    unittest.main()
