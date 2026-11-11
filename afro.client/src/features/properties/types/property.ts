export const PROPERTY_PURPOSES = {
    Rent: 1,
    Sale: 2,
} as const;

export type PropertyPurpose = (typeof PROPERTY_PURPOSES)[keyof typeof PROPERTY_PURPOSES];

export const PROPERTY_TYPES = {
    House: 1,
    Apartment: 2,
    GuestHouse: 3,
    Commercial: 4,
    Land: 5,
} as const;

export type PropertyType = (typeof PROPERTY_TYPES)[keyof typeof PROPERTY_TYPES];

export const LISTING_STATUSES = {
    Draft: 1,
    Pending: 2,
    Published: 3,
    Archived: 4,
} as const;

export type ListingStatus = (typeof LISTING_STATUSES)[keyof typeof LISTING_STATUSES];