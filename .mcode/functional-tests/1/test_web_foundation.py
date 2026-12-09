import os, requests
BASE = f"http://localhost:{os.environ.get('PORT','5080')}"

def test_root_redirects_to_install():
    r = requests.get(BASE + "/", allow_redirects=False, timeout=30)
    assert r.status_code in (301, 302, 307, 308)
    assert "/install" in r.headers["Location"]

def test_install_page_served():
    r = requests.get(BASE + "/install", timeout=30)
    assert r.status_code == 200
    assert "html" in r.headers.get("Content-Type", "").lower()
    assert "install" in r.text.lower()

def test_unknown_path_not_500():
    r = requests.get(BASE + "/this-does-not-exist-ftrun", allow_redirects=False, timeout=30)
    assert r.status_code < 500

def test_install_static_asset_or_wizard_post_validation():
    r = requests.post(BASE + "/install", data={}, allow_redirects=False, timeout=30)
    assert r.status_code < 500
