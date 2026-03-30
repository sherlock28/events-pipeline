import http from 'k6/http';
import { check, group, sleep } from 'k6';
import { Counter, Trend } from 'k6/metrics';

// Configuración de la API
const BASE_URL = __ENV.API_URL || 'http://localhost:5000';

// Métricas personalizadas
const eventCounter = new Counter('events_sent');
const responseTime = new Trend('response_time');

// Opciones de test
export const options = {
  stages: [
    { duration: '30s', target: 200 },   // Ramp-up: 0 a 200 usuarios
    { duration: '1m', target: 750 },    // Ramp-up: 200 a 750 usuarios
    { duration: '2m', target: 750 },    // Stay: 750 usuarios constant
    { duration: '30s', target: 0 },    // Ramp-down: 750 a 0 usuarios
  ],
  thresholds: {
    http_req_duration: ['p(95)<200'],         // 95% < 200ms
    'http_req_failed': ['rate<0.1'],          // tasa de fallo < 10%
  },
};

// Generar un GUID v4 random
function generateUUID() {
  return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
    const r = (Math.random() * 16) | 0;
    const v = c === 'x' ? r : (r & 0x3) | 0x8;
    return v.toString(16);
  });
}

// Tipos de eventos comunes
const eventTypes = [
  'user.created',
  'user.updated',
  'user.deleted',
  'order.placed',
  'order.shipped',
  'order.delivered',
  'payment.received',
  'payment.failed',
  'product.viewed',
  'product.added_to_cart',
  'authentication.login',
  'authentication.logout',
  'authentication.failed',
  'data.sync',
  'error.occurred',
];

const sources = [
  'web-app',
  'mobile-app',
  'admin-console',
  'backend-service',
  'webhook',
  'scheduler',
];

const severities = [
  'info',
  'warning',
  'error',
  'critical',
];

const statuses = [
  'pending',
  'processing',
  'completed',
  'failed',
];

const tags = [
  'important',
  'retention',
  'analytics',
  'audit',
  'real-time',
  'batch',
  'user-event',
  'system-event',
];

// Generar un evento random
function generateRandomEvent() {
  const numTags = Math.floor(Math.random() * 3) + 1; // 1-3 tags
  const selectedTags = [];
  for (let i = 0; i < numTags; i++) {
    selectedTags.push(tags[Math.floor(Math.random() * tags.length)]);
  }

  return {
    eventType: eventTypes[Math.floor(Math.random() * eventTypes.length)],
    source: sources[Math.floor(Math.random() * sources.length)],
    actorId: Math.random() > 0.2 ? generateUUID() : null,
    targetId: Math.random() > 0.3 ? generateUUID() : null,
    severity: severities[Math.floor(Math.random() * severities.length)],
    payload: JSON.stringify({
      random: Math.random(),
      timestamp: new Date().toISOString(),
      data: `Sample payload data ${Math.floor(Math.random() * 10000)}`,
    }),
    tags: selectedTags,
    status: statuses[Math.floor(Math.random() * statuses.length)],
    correlationId: Math.random() > 0.5 ? generateUUID() : null,
  };
}

// Test principal
export default function () {
  group('Event Ingestion', function () {
    const event = generateRandomEvent();

    const payload = JSON.stringify(event);
    const params = {
      headers: {
        'Content-Type': 'application/json',
      },
    };

    const response = http.post(`${BASE_URL}/events`, payload, params);

    // Registrar métrica
    eventCounter.add(1);
    responseTime.add(response.timings.duration);

    // Validaciones
    check(response, {
      'status es 202': (r) => r.status === 202,
      'status es 2xx': (r) => r.status >= 200 && r.status < 300,
      'tiempo respuesta < 500ms': (r) => r.timings.duration < 500,
      'response contiene Id': (r) => r.body && r.body.includes('id'),
    });

    // Log de errores
    if (response.status !== 202) {
      console.warn(
        `Error: ${response.status} - ${response.body}`
      );
    }
  });

  sleep(Math.random() * 0.5); // Sleep 0-2 segundos entre requests
}

// Setup inicial
export function setup() {
  console.log(`Iniciando test de carga contra: ${BASE_URL}`);
}

// Teardown final
export function teardown(data) {
  console.log(`Test de carga finalizado. Total de eventos enviados: ${eventCounter.value}`);
}
