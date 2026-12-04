# КТ3. Работа с Petstore API

| Сущность | Операция | Что проверяет тест |
|---|---|---|
| User | POST /user | В ответе указан ID, созданная запись доступна по имени пользователя |
| User | GET /user/{username} | ID, имя пользователя и firstName совпадают с отправленными |
| User | PUT /user/{username} | Повторный GET показывает новое firstName и прежний ID |
| User | DELETE /user/{username} | Удаление возвращает 200, следующее чтение — 404 |
| Store | GET /store/inventory | Остатки представлены непустым словарём с неотрицательными целыми значениями |
| Store | POST /store/order | Созданный заказ получил ID и сохранил количество и статус |
| Store | GET /store/order/{id} | Вернулся заказ с нужным ID, товаром, количеством, статусом и признаком завершения |
| Store | DELETE /store/order/{id} | Заказ удалён, последующий GET возвращает 404 |

[BaseRequest](client.py) собирает адрес из базового URL и пути, отправляет JSON и проверяет HTTP-код. Адрес можно изменить через PETSTORE_URL. [Пример из условия](https://github.com/sadboy2001/api_testing/blob/ca5b260cc4598404b5552f211a90b75b01c8f48e/api_testing/base_request.py) · [Тесты](test_petstore.py) · [Журнал запуска](run.txt)

Из корня репозитория выполнить:

```bash
python -m pip install -r KT3/requirements.txt
python -m pytest -v KT3
```
