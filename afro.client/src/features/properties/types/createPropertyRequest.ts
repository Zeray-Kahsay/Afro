


export interface CreatePropertyRequest {
  ownerId: string;
  title: string;
  description: string;
  price: number;

  propertyPurposeId: string;
  propertyTypeId: string;

  bedrooms: number | null;
  bathrooms: number | null;
  area: number | null; 
  
  country: string;
  city: string;
  addressLine: string | null; 

}