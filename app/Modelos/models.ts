export interface Person {
  id: number;
  fullName: string;
  email?: string;
}

export interface Item {
  id: number;
  name: string;
  price: number;
  stock: number;
}

export interface CreateOrderDetail {
  itemId: number;
  quantity: number;
  unitPrice: number;
}

export interface CreateOrderRequest {
  personId: number;
  details: CreateOrderDetail[];
}

export interface OrderDetail {
  id: number;
  itemId: number;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
  item?: Item;
}

export interface Order {
  id: number;
  personId: number;
  orderDate: string;
  createdAt: string;
  total: number;
  person?: Person;
  details: OrderDetail[];
}
