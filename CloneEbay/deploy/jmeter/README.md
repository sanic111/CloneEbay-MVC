# Load / security testing with Apache JMeter  (skeleton - Member 5)

Targets from the requirements:
* product list and product detail answer in **< 1 s** (use p95 of the "Duration Assertion")
* system keeps working with many concurrent users
* rate limiting answers **HTTP 429** (login/register: 10 requests / minute / IP, everything else: 300 / minute / IP)

Suggested test plan (create `cloneebay.jmx` here and commit it):

| Thread group | Requests | Users | Check |
|---|---|---|---|
| Browse | GET `/Products`, GET `/Products?keyword=lamp&sortBy=price_asc`, GET `/Products/Details/1` | 100, ramp-up 30 s, loop 20 | 200, p95 < 1000 ms |
| Login abuse | POST `/Auth/Login` with a wrong password (needs the anti-forgery token: use a Regular Expression Extractor on the GET `/Auth/Login` page) | 20, no ramp-up | after 10 requests the server answers 429 |
| Health | GET `/health` | 5 | 200 |

Run headless and produce an HTML report:

```
jmeter -n -t cloneebay.jmx -l result.jtl -e -o report/
```
