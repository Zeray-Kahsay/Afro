import type { PropertyPurpose, PropertyType } from "./property";



export interface CreatePropertyRequest {
  ownerId: string;
  title: string;
  description: string;
  price: number;
  purpose: PropertyPurpose;
  type: PropertyType;
  bedrooms: number | null;
  bathrooms: number | null;
  area: number | null; 
  country: string;
  city: string;
  addressLine: string | null; 

}