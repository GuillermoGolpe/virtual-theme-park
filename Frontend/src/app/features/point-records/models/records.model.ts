export interface PointRecordIncome {
  type: 'income';
  attractionId: string;
  attractionName: string;
  specialEventId: string | null;
  specialEventName: string | null;
  activeStrategy: string;
  time: string;
  points: number;
}

export interface PointRecordExpense {
  type: 'expense';
  rewardId: string;
  rewardName: string;
  time: string; 
  points: number;
}

export type PointRecordResponse = PointRecordIncome | PointRecordExpense;

