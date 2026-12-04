import pytest
import requests

from KT3.client import BaseRequest
from KT3.fixtures import order_data, saved_order, saved_user, user_data


@pytest.fixture
def api():
    with requests.Session() as session:
        yield BaseRequest(session)
