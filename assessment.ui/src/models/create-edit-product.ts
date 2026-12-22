export type CreateEditProduct ={
  description: string;
  price: number | null;
  allowNegativeStock: boolean;
  stock: number;
}