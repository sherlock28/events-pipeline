CREATE TABLE IF NOT EXISTS events (
    id UUID PRIMARY KEY,
    event_type TEXT NOT NULL,
    source TEXT,
    actor_id UUID,
    target_id UUID,
    severity TEXT,
    payload JSONB,
    tags TEXT[],
    status TEXT,
    correlation_id UUID,
    created_at TIMESTAMPTZ NOT NULL
);

-- Índices recomendados
CREATE INDEX IF NOT EXISTS idx_events_event_type ON events (event_type);
CREATE INDEX IF NOT EXISTS idx_events_created_at ON events (created_at DESC);
CREATE INDEX IF NOT EXISTS idx_events_tags ON events USING GIN (tags);
CREATE INDEX IF NOT EXISTS idx_events_payload ON events USING GIN (payload jsonb_path_ops);
