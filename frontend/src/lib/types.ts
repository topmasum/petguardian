// Types that mirror documentation/API_CONTRACT.md. Keep them in sync with the backend.

export type UserRole = "Owner" | "Caregiver" | "Admin";
export type ServiceType =
  | "Boarding" | "HouseSitting" | "DropInVisit" | "DayCare" | "DogWalking" | "Grooming" | "Training";
export type PriceUnit = "PerHour" | "PerVisit" | "PerDay" | "PerNight";
export type PetSpecies = "Dog" | "Cat" | "Bird" | "Rabbit" | "Fish" | "Other";

export interface Profile {
  id: string;
  email: string;
  fullName: string;
  role: UserRole | null;
  isOnboarded: boolean;
  phoneNumber: string | null;
  city: string | null;
  area: string | null;
  isActive: boolean;
  averageRating: number;
  reviewCount: number;
  createdAt: string;
  avatarPath: string | null;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

/** RFC 9457 problem details, as returned by the API on errors. */
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  errors?: Record<string, string[]>;
  traceId?: string;
}

export const SERVICE_LABELS: Record<ServiceType, string> = {
  DogWalking: "Dog walking",
  DayCare: "Day care",
  Boarding: "Boarding",
  HouseSitting: "House sitting",
  DropInVisit: "Drop-in visit",
  Grooming: "Grooming",
  Training: "Training",
};

export const PRICE_UNIT_LABELS: Record<PriceUnit, string> = {
  PerHour: "per hour",
  PerVisit: "per visit",
  PerDay: "per day",
  PerNight: "per night",
};

// ---------- pets ----------
export type PetSex = "Unknown" | "Male" | "Female";

export interface Pet {
  id: string;
  name: string;
  species: PetSpecies;
  breed: string | null;
  sex: PetSex;
  dateOfBirth: string | null;   // "2022-05-01"
  weightKg: number | null;
  isVaccinated: boolean;
  medicalNotes: string | null;
  behaviorNotes: string | null;
  createdAt: string;
  updatedAt: string;
  photoPath: string | null;
}

export type PetRequest = Omit<Pet, "id" | "createdAt" | "updatedAt" | "photoPath" | "species"> & { species: PetSpecies | null };

// ---------- caregivers ----------
export type VerificationStatus = "NotSubmitted" | "Pending" | "Approved" | "Rejected";
export type DayOfWeek = "Sunday" | "Monday" | "Tuesday" | "Wednesday" | "Thursday" | "Friday" | "Saturday";
export const DAYS: DayOfWeek[] = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];

export interface CaregiverSummary {
  id: string;
  fullName: string;
  city: string;
  area: string | null;
  yearsOfExperience: number;
  averageRating: number;
  reviewCount: number;
  lowestPrice: number | null;
  services: ServiceType[];
  avatarPath: string | null;
}

export interface CaregiverService {
  id: string;
  serviceType: ServiceType;
  price: number;
  priceUnit: PriceUnit;
  description: string | null;
}

export interface AvailabilitySlot {
  dayOfWeek: DayOfWeek;
  startTime: string; // "09:00:00"
  endTime: string;
}

export interface CaregiverDetail {
  id: string;
  fullName: string;
  bio: string;
  yearsOfExperience: number;
  city: string;
  area: string | null;
  timeZone: string;
  verificationStatus: VerificationStatus;
  averageRating: number;
  reviewCount: number;
  services: CaregiverService[];
  availability: AvailabilitySlot[];
  avatarPath: string | null;
}

// ---------- bookings ----------
export type BookingStatus = "Pending" | "Accepted" | "Rejected" | "InProgress" | "Completed" | "Cancelled" | "Expired";

export interface BookingSummary {
  id: string;
  status: BookingStatus;
  serviceType: ServiceType;
  startsAt: string;
  endsAt: string;
  totalAmount: number;
  ownerId: string;
  ownerName: string;
  caregiverId: string;
  caregiverName: string;
  petNames: string[];
  createdAt: string;
}

export interface BookingDetail {
  id: string;
  status: BookingStatus;
  serviceType: ServiceType;
  unitPrice: number;
  priceUnit: PriceUnit;
  totalAmount: number;
  startsAt: string;
  endsAt: string;
  ownerId: string;
  ownerName: string;
  caregiverId: string;
  caregiverName: string;
  ownerNotes: string | null;
  cancellationReason: string | null;
  respondedAt: string | null;
  startedAt: string | null;
  completedAt: string | null;
  cancelledAt: string | null;
  pets: { id: string; name: string; species: PetSpecies }[];
  history: { fromStatus: BookingStatus | null; toStatus: BookingStatus; changedById: string | null; reason: string | null; at: string }[];
  createdAt: string;
}

// ---------- reviews ----------
export interface Review {
  id: string;
  bookingId: string;
  reviewerId: string;
  reviewerName: string;
  reviewerRole: UserRole | null;
  revieweeId: string;
  revieweeName: string;
  rating: number;
  comment: string | null;
  createdAt: string;
}

export const STATUS_LABELS: Record<BookingStatus, string> = {
  Pending: "Waiting for reply",
  Accepted: "Confirmed",
  Rejected: "Declined",
  InProgress: "Happening now",
  Completed: "Completed",
  Cancelled: "Cancelled",
  Expired: "Expired",
};

// ---------- caregiver setup ----------
export interface CaregiverDocument {
  id: string;
  documentType: "NationalId" | "Certificate" | "Other";
  originalFileName: string;
  contentType: string;
  fileSizeBytes: number;
  status: VerificationStatus;
  rejectionReason: string | null;
  createdAt: string;
}

// ---------- messaging ----------
export interface ConversationSummary {
  id: string;
  bookingId: string | null;
  otherUserId: string;
  otherUserName: string;
  lastMessage: string | null;
  lastMessageAt: string | null;
  unreadCount: number;
  createdAt: string;
}

export interface Message {
  id: string;
  conversationId: string;
  senderId: string;
  senderName: string;
  body: string | null;
  createdAt: string;
}

// ---------- notifications ----------
export interface AppNotification {
  id: string;
  type: string;
  title: string;
  body: string;
  bookingId: string | null;
  conversationId: string | null;
  isRead: boolean;
  readAt: string | null;
  createdAt: string;
}

export interface FeaturedReview {
  id: string;
  reviewerName: string;
  reviewerRole: UserRole | null;
  revieweeName: string;
  revieweeRole: UserRole | null;
  serviceType: ServiceType;
  rating: number;
  comment: string;
  createdAt: string;
}

export interface ReviewHighlights {
  items: FeaturedReview[];
  totalReviews: number;
  averageRating: number;
  verifiedCaregivers: number;
}
