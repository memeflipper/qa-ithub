import os



class BaseRequest:
    def __init__(self, session, base_url=None):
        self.session = session
        self.session.headers.update({"Accept": "application/json"})
        self.base_url = (base_url or os.getenv("PETSTORE_URL", "https://petstore.swagger.io/v2")).rstrip("/")

    def request(self, method, path, body=None, expected=200):
        response = self.session.request(method, self.base_url + path, json=body, timeout=15)
        allowed = (expected,) if isinstance(expected, int) else expected
        assert response.status_code in allowed, (method, path, response.status_code, response.text[:300])
        return response
