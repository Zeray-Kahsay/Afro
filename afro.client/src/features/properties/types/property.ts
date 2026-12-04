export const LISTING_STATUSES = {
    Draft: "Draft",
    Published: "Published",
    Reserved: "Reserved",
    Sold: "Sold",
    Rented: "Rented",
    Archived: "Archived",
} as const;

export type ListingStatus =
    (typeof LISTING_STATUSES)[keyof typeof LISTING_STATUSES];

export interface PropertyConfiguration {
    id: string;
    code: string;
    name: string;
}

export interface PropertySummary {
    id: string;
    title: string;
    price: number;
    city: string;
    ownerName: string;
    ownerPhoneNumber: string;
    propertyPurpose: PropertyConfiguration;
    propertyType: PropertyConfiguration;
    status: ListingStatus;
    coverImageUrl: string | null;
    createdAtUtc: string;
}

export interface SearchPropertiesResponse {
    properties: PropertySummary[];
    nextCursorCreatedAtUtc: string | null;
    nextCursorId: string | null;
}

export interface SearchPropertiesParams {
    search?: string;
    ownerPhoneNumber?: string;
    propertyPurposeId?: string;
    propertyTypeId?: string;
    status?: ListingStatus;
    country?: string;
    city?: string;
    minPrice?: number;
    maxPrice?: number;
    cursorCreateAtUtc?: string;
    cursorId?: string;
    pageSize?: number;
}