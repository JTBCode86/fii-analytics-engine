import tempfile
import unittest
from pathlib import Path

from check_coverage import check_coverage


class CoverageCheckTests(unittest.TestCase):
    def setUp(self):
        self.directory = tempfile.TemporaryDirectory()
        self.addCleanup(self.directory.cleanup)
        self.report = Path(self.directory.name) / "coverage.xml"

    def write_report(self, covered, total):
        self.report.write_text(
            f'<coverage lines-covered="{covered}" lines-valid="{total}"/>', encoding="utf-8"
        )

    def test_exactly_95_percent_passes(self):
        self.write_report(19, 20)
        self.assertEqual((19, 20), check_coverage(self.report))

    def test_below_95_percent_fails_even_if_display_rounds_up(self):
        self.write_report(189999, 200000)
        with self.assertRaisesRegex(ValueError, "abaixo de 95%"):
            check_coverage(self.report)

    def test_empty_or_invalid_counts_fail(self):
        for covered, total in [(0, 0), (-1, 20), (21, 20)]:
            with self.subTest(covered=covered, total=total):
                self.write_report(covered, total)
                with self.assertRaisesRegex(ValueError, "inválidas"):
                    check_coverage(self.report)


if __name__ == "__main__":
    unittest.main()
