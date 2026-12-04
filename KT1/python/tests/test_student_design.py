import pytest

from gilded_rose import GildedRose, Item


@pytest.mark.parametrize(
    "name, days, quality, expected_days, expected_quality",
    [
        pytest.param("Лён", 0, 8, -1, 6, id="T02"),
        pytest.param("Backstage passes to a TAFKAL80ETC concert", 11, 12, 10, 13, id="T06"),
        pytest.param("Backstage passes to a TAFKAL80ETC concert", 10, 12, 9, 14, id="T07"),
        pytest.param("Conjured Mana Cake", 1, 8, 0, 6, id="T10"),
    ],
)
def test_one_day(name, days, quality, expected_days, expected_quality):
    item = Item(name, days, quality)
    GildedRose([item]).update_quality()
    assert (item.sell_in, item.quality) == (expected_days, expected_quality)
