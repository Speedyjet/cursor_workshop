
import React, { useEffect, useMemo, useState } from 'react';
import { OrderDto } from '../api/orders';

type Props = {
  orders: OrderDto[];
  onlyReady?: boolean;
};

function ageHours(iso: string) {
  const dt = new Date(iso).getTime();
  const now = Date.now();
  return Math.round((now - dt) / (1000 * 60 * 60));
}

export const OrdersTable: React.FC<Props> = ({ orders, onlyReady }) => {
  const filtered = useMemo(() => {
    return onlyReady ? orders.filter(o => o.status === 'ReadyToShip') : orders;
  }, [orders, onlyReady]);

  return (
    <table style={{ width: '100%', borderCollapse: 'collapse' }}>
      <thead>
        <tr>
          <th style={{ textAlign: 'left', borderBottom: '1px solid #ccc' }}>#</th>
          <th style={{ textAlign: 'left', borderBottom: '1px solid #ccc' }}>Number</th>
          <th style={{ textAlign: 'left', borderBottom: '1px solid #ccc' }}>Status</th>
          <th style={{ textAlign: 'left', borderBottom: '1px solid #ccc' }}>Customer</th>
          <th style={{ textAlign: 'left', borderBottom: '1px solid #ccc' }}>Updated</th>
          <th style={{ textAlign: 'left', borderBottom: '1px solid #ccc' }}>Age (h)</th>
        </tr>
      </thead>
      <tbody>
        {filtered.map((o, i) => (
          <tr key={o.id}>
            <td>{i + 1}</td>
            <td>{o.number}</td>
            <td>{o.status}</td>
            <td>{o.customer}</td>
            <td>{new Date(o.updatedAt).toLocaleString()}</td>
            <td>{ageHours(o.updatedAt)}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
};
