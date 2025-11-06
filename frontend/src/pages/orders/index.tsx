
import React, { useEffect, useState } from 'react';
import { createRoot } from 'react-dom/client';
import { fetchReadyToShip, OrderDto } from '../../api/orders';
import { OrdersTable } from '../../components/OrdersTable';

const OrdersPage: React.FC = () => {
  const [orders, setOrders] = useState<OrderDto[]>([]);
  const [onlyReady, setOnlyReady] = useState(true);
  const [hours, setHours] = useState(24);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    setLoading(true);
    setError(null);
    fetchReadyToShip(hours)
      .then(setOrders)
      .catch((e) => setError(String(e)))
      .finally(() => setLoading(false));
  }, [hours]);

  return (
    <div style={{ maxWidth: 900, margin: '2rem auto', fontFamily: 'system-ui, sans-serif' }}>
      <h1>Orders — Ready to Ship</h1>
      <div style={{ display: 'flex', gap: '1rem', alignItems: 'center', marginBottom: '1rem' }}>
        <label>
          <input
            type="checkbox"
            checked={onlyReady}
            onChange={(e) => setOnlyReady(e.target.checked)}
          />{" "}
          Ready to ship (UI filter)
        </label>
        <label>
          Window (hours):{" "}
          <input
            type="number"
            min={1}
            value={hours}
            onChange={(e) => setHours(Number(e.target.value || 24))}
            style={{ width: 80 }}
          />
        </label>
        <button onClick={() => {
          setLoading(true);
          setError(null);
          fetchReadyToShip(hours).then(setOrders).catch((e)=>setError(String(e))).finally(()=>setLoading(false));
        }}>Reload</button>
      </div>

      {loading && <p>Loading…</p>}
      {error && <p style={{ color: 'tomato' }}>{error}</p>}
      {!loading && !error && <OrdersTable orders={orders} onlyReady={onlyReady} />}
    </div>
  );
};

const root = createRoot(document.getElementById('root')!);
root.render(<OrdersPage />);
