export type Product = {
  id: number;
  description: string;
  price: number | null;
  allowNegativeStock: boolean;
  stock: number;
  createDateUTC: string;
  lastUpdateUTC: string;
}
