class TestUsers:
    def test_create_user(self, api, user_data):
        reply = api.request("POST", "/user", user_data).json()
        path = "/user/" + user_data["username"]
        try:
            assert int(reply["message"]) == user_data["id"]
            assert api.request("GET", path).json()["username"] == user_data["username"]
        finally:
            api.request("DELETE", path)

    def test_read_user(self, api, saved_user, user_data):
        actual = api.request("GET", saved_user).json()
        for field in ("id", "username", "firstName"):
            assert actual[field] == user_data[field]

    def test_update_name(self, api, saved_user, user_data):
        api.request("PUT", saved_user, {**user_data, "firstName": "Lina"})
        actual = api.request("GET", saved_user).json()
        assert actual["firstName"] == "Lina"
        assert actual["id"] == user_data["id"]

    def test_delete_user(self, api, saved_user):
        api.request("DELETE", saved_user)
        api.request("GET", saved_user, expected=404)


class TestStore:
    def test_inventory(self, api):
        inventory = api.request("GET", "/store/inventory").json()
        assert isinstance(inventory, dict)
        assert inventory
        for count in inventory.values():
            assert type(count) is int and count >= 0

    def test_place_order(self, api, order_data):
        order = api.request("POST", "/store/order", order_data).json()
        try:
            assert order["id"] > 0
            assert order["quantity"] == order_data["quantity"]
            assert order["status"] == "placed"
        finally:
            api.request("DELETE", f"/store/order/{order['id']}")

    def test_read_order(self, api, saved_order, order_data):
        order = api.request("GET", saved_order).json()
        assert saved_order.endswith("/" + str(order["id"]))
        for field in ("petId", "quantity", "status", "complete"):
            assert order[field] == order_data[field]

    def test_delete_order(self, api, saved_order):
        api.request("DELETE", saved_order)
        api.request("GET", saved_order, expected=404)
