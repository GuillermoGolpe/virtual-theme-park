export interface AttractionSelection {
  id: string;
  name: string;
}

export interface AttractionDetails {
  id: string;
  name: string;
  minAge: number;
  capacity: number;
  visitorCount: number;
}

export interface AccessRequest {
  id: string; 
}

export interface ApiError {
  message: string;
  statusCode: number;
}