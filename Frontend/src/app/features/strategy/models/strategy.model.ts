export interface GetStrategyResponse {
  strategy: string;
}

export interface SetStrategyRequest {
  strategyType: string;
}

export interface Strategy {
  id: string;
  name: string;
}