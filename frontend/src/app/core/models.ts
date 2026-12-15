export interface Room {
  id: number;
  name: string;
  capacity: number;
  floor: number;
}

/** Times are ISO 8601 strings in UTC as returned by the API. */
export interface Booking {
  id: number;
  roomId: number;
  roomName: string;
  title: string;
  bookedBy: string;
  bookedByEmailMasked: string;
  startTime: string;
  endTime: string;
  createdAt: string;
}

export interface CreateBookingRequest {
  roomId: number;
  title: string;
  bookedBy: string;
  bookedByEmail: string;
  startTime: string;
  endTime: string;
}

/** RFC 7807 ProblemDetails, plus `errors` for model-validation failures. */
export interface ApiError {
  status?: number;
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}
