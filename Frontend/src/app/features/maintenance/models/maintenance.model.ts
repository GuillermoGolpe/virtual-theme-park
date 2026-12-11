export interface AttractionSelection {
  id: string;
  name: string;
}

export interface CreatePreventiveMaintenanceRequest {
  date: string;
  duration: number;
  description: string;
}

export interface ApiError {
  message: string;
  statusCode: number;
}
