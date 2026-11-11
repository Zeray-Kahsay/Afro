import { baseApi } from "@/api/baseApi";
import type { CreatePropertyRequest } from "../types/createPropertyRequest";
import type { ListingStatus, PropertyPurpose, PropertyType } from "../types/property";

export interface PropertyResponse {
    id: string;
    ownerId: string;
    title: string;
    description: string; 
    price: number;
    purpose: PropertyPurpose;
    type: PropertyType;
    status: ListingStatus;
    country: string;
    city: string;
    addressLine: string | null;
}

export const propertyApi = baseApi.injectEndpoints({
    endpoints: (builder) => ({
        createProperty: builder.mutation<PropertyResponse, CreatePropertyRequest>({
            query: body => ({
                url: "/properties",
                method: "POST",
                body,
            }),
            invalidatesTags: ["Properties"],
        }),



    }),// end of endpoints
});// end of propertyApi

export const {
    useCreatePropertyMutation,
} = propertyApi;

