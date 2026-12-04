from uuid import uuid4

import pytest

@pytest.fixture
def user_data():
    key = uuid4().hex[:12]
    return {"id": int(key, 16), "username": "shelf_" + key, "firstName": "Mira"}


@pytest.fixture
def order_data():
    return {"id": 0, "petId": 2, "quantity": 3, "status": "placed", "complete": False}


@pytest.fixture
def saved_user(api, user_data):
    api.request("POST", "/user", user_data)
    path = "/user/" + user_data["username"]
    try:
        yield path
    finally:
        if api.request("GET", path, expected=(200, 404)).status_code == 200:
            api.request("DELETE", path)


@pytest.fixture
def saved_order(api, order_data):
    order = api.request("POST", "/store/order", order_data).json()
    path = f"/store/order/{order['id']}"
    try:
        yield path
    finally:
        if api.request("GET", path, expected=(200, 404)).status_code == 200:
            api.request("DELETE", path)
