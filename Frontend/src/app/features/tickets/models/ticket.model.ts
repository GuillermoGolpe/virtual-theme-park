export interface BuyTicketRequest {
  ticketDate: string;         // yyyy-MM-ddTHH:mm:ss
  specialEventId: string | null;
}

export interface IdResponse {
  id: string;
}

export interface TicketResponse {
  qrCode: string;
  visitDate: string;
  eventName: string;
}
