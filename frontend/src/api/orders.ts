
export type OrderDto = {
  id: string;
  number: string;
  status: string;
  updatedAt: string;
  customer: string;
};

export async function fetchReadyToShip(hours = 24): Promise<OrderDto[]> {
  const resp = await fetch(`http://localhost:5179/orders/ready-to-ship?hours=${hours}`);
  if (!resp.ok) throw new Error('Failed to fetch orders');
  return resp.json();
}
