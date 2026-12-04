import { baseApi } from "@/api/baseApi";
import type { CreatePropertyRequest } from "../types/createPropertyRequest";
import type { ListingStatus, SearchPropertiesParams, SearchPropertiesResponse } from "../types/property";

export interface PropertyResponse {
    id: string;
    ownerId: string;
    title: string;
    description: string; 
    price: number;
    propertyPurpose: {
        id: string;
        code: string;
        name: string;
    };
    propertyType: {
        id: string;
        code: string;
        name: string;
    };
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

        searchProperties: builder.query<SearchPropertiesResponse, SearchPropertiesParams>({
            query: (params) => ({
                url: "/properties",
                method: "GET",
                params,
            }),
            providesTags: (result) => 
                result 
               ? [
                    ...result.properties.map((property) => ({ type: "Properties" as const, id: property.id })),
                    { type: "Properties", id: "LIST" },
                ] 
                : [{ type: "Properties", id: "LIST" }],
        })
            ,          



    }),// end of endpoints
});// end of propertyApi

export const {
    useCreatePropertyMutation,
    useSearchPropertiesQuery,

} = propertyApi;

