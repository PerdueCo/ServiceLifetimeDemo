import http from 'k6/http';
import { check, sleep } from 'k6';
import { Trend } from 'k6/metrics';

export let options = {
  vus: 50,
  duration: '30s',
  thresholds: {
    http_req_duration: ['p(95)<1000']
  }
};

const asyncUrl = 'http://host.docker.internal:5001/api/Data/async-demo';
const blockingUrl = 'http://host.docker.internal:5002/api/Data/blocking-demo';

let asyncTrend = new Trend('async_latency');
let blockingTrend = new Trend('blocking_latency');

export default function () {
  let a = http.get(asyncUrl);
  check(a, { 'async 200': (r) => r.status === 200 });
  asyncTrend.add(a.timings.duration);

  let b = http.get(blockingUrl);
  check(b, { 'blocking 200': (r) => r.status === 200 });
  blockingTrend.add(b.timings.duration);

  sleep(0.05);
}
