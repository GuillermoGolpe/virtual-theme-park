export interface RewardResponse {
  id: string;
  name: string;
  description: string;
  price: number;
  stock: number;
  requiredLevel: string | null;
}

export interface CreateRewardRequest {
  name: string;
  description: string;
  price: number;
  stock: number;
  requiredLevel: string | null;
}
