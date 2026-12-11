export interface GetEventResponse {
  id: string;
  name: string;
  additionalCost: number;
  capacity: number;        
  date: string;            //(yyyy-MM-ddTHH:mm:ss)
}

export interface CreateSpecialEventRequest {
  name: string;
  additionalCost: number;
  capacity: number;
  date: string;            //(yyyy-MM-ddTHH:mm:ss)
}

export interface IdResponse {
  id: string;
}
