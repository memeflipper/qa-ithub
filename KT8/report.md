# КТ8. Как браузеры проходят тесты CSS Flexbox

| Браузер | Версия | Дата прогона | Ревизия WPT |
|---|---|---|---|
| Chrome | 161.0.8199.2 | 2026-12-04 | 27bce5973 |
| Firefox | 164.0a1 | 2026-12-04 | 27bce5973 |
| Safari | 257 preview | 2026-12-04 | 383edfaa8 |

| Проверка и ссылка | Chrome | Firefox | Safari |
|---|---|---|---|
| [align-baseline.html](https://blitz.is/wpt/css/css-flexbox/align-baseline.html) | PASS | PASS | PASS |
| [align-content-horiz-001a.html](https://blitz.is/wpt/css/css-flexbox/align-content-horiz-001a.html) | 72/72 | 72/72 | 72/72 |
| [align-content-rounding.html](https://blitz.is/wpt/css/css-flexbox/align-content-rounding.html) | PASS | PASS | PASS |
| [align-self-016.html](https://blitz.is/wpt/css/css-flexbox/align-self-016.html) | PASS | FAIL | FAIL |
| [align-self-baseline-with-flex-wrap.html](https://blitz.is/wpt/css/css-flexbox/align-self-baseline-with-flex-wrap.html) | 16/16 | 16/16 | 16/16 |
| [aspect-ratio-intrinsic-size-009.html](https://blitz.is/wpt/css/css-flexbox/aspect-ratio-intrinsic-size-009.html) | PASS | PASS | FAIL |
| [dynamic-orthogonal-flex-item.html](https://blitz.is/wpt/css/css-flexbox/dynamic-orthogonal-flex-item.html) | PASS | FAIL | PASS |
| [flex-aspect-ratio-img-column-008.html](https://blitz.is/wpt/css/css-flexbox/flex-aspect-ratio-img-column-008.html) | PASS | FAIL | PASS |
| [flex-container-max-content-002.tentative.html](https://blitz.is/wpt/css/css-flexbox/flex-container-max-content-002.tentative.html) | 22/24 | 8/24 | 24/24 |
| [flex-container-min-content-002.tentative.html](https://blitz.is/wpt/css/css-flexbox/flex-container-min-content-002.tentative.html) | 22/24 | 8/24 | 24/24 |

## Почему расходится результат align-self-016

Контейнер шириной 100 пикселей раскладывает элементы колонкой с переносом. В исследуемом элементе с align-self: start лежат два зелёных квадрата по 100 × 100. Соседний элемент имеет ширину 200 пикселей. Когда ширина flex-линии определилась, квадраты должны поместиться рядом. Верхнюю половину закрывают квадраты, нижнюю заполняет зелёный фон. Итоговый рисунок должен совпасть с эталоном — зелёным квадратом 200 × 200 без видимой красной области. Исходник теста: https://blitz.is/wpt/css/css-flexbox/align-self-016.html?tab=test-source · Исходник эталона: https://blitz.is/wpt/css/css-flexbox/align-self-016.html?tab=ref-source

## Повторная проверка

Запустить align-self-016 в Firefox 164.0a1 на ревизии 27bce5973 и снять изображение теста, эталон и их пиксельную разницу при одинаковых масштабе и размере окна. Если несовпадение повторится, сохранить область различий и измерить ширину элемента, чтобы проверить гипотезу о переносе второго квадрата. Если изображения совпадут, сверить платформу и настройки опубликованного прогона, а устойчивость результата проверить повторным запуском.
