export interface CreateAttractionRequest {
  name: string;
  type: 'Rollercoaster' | 'Simulator' | 'Show' | 'InteractiveZone'; 
  minAge: number;
  capacity: number;
  description: string;
}

export interface ModifyAttractionParamsRequest extends CreateAttractionRequest {}

export interface AttractionResponse {
  id: string;
  name: string;
  // type: 'Rollercoaster' | 'Simulator' | 'Show' | 'InteractiveZone';
  type: string;
  minAge: number;
  capacity: number;
  visitorCount: number;
  description?: string | null;
  activeIncidents: IncidentResponse[]; 
}

export interface IncidentResponse {
  description: string;
  isMaintenance: boolean;
}

export interface IncidentRequest {
  incident: string;
}
