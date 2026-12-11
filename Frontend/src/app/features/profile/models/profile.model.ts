export interface ModifyUserRequest {
  firstName: string; 
  lastName: string;
  password: string; 
  birthDate: string;
}

export interface GetCurrentUserResponse {
  id: string; 
  nfc: string; 
  email: string;
  firstName: string; 
  lastName: string;
  password: string; 
  isVisitor: boolean;
  isOperator: boolean;
  isAdmin: boolean;
  visitorProfile: GetCurrentUserVisitorProfileResponse | null;
}

export interface GetCurrentUserVisitorProfileResponse {
  id: string;
  birthDate: string;
  membership: string; 
  currentAttractionId: string | null,
  totalPoints: number,
}
