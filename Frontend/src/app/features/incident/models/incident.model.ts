export interface Attraction {
  id: string;
  name: string;
}

export interface CreateIncidentRequest {
  attractionId: string;
  description: string;
}

export interface UiIncident {
  attractionId: string;
  attractionName: string;
  description: string;
  isMaintenance: boolean;
}
