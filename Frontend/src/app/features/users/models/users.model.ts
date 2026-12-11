export interface GetUserResponse {
  id: string; 
  nfc: string; 
  email: string;
  firstName: string; 
  lastName: string;
  isVisitor: boolean;
  isOperator: boolean;
  isAdmin: boolean;
  visitorProfile: GetUserVisitorProfileResponse | null;
}

export interface GetUserVisitorProfileResponse {
  id: string;
  birthDate: string;
  membership: string; 
  currentAttractionId: string | null,
}

export interface CreateUserRequest {
  name: string,
  lastName: string,
  email: string,
  password: string,
  isVisitor: boolean,
  isOperator: boolean,
  isAdmin: boolean,
  dateOfBirth: string | null,
  membrshipType: string | null,
}
