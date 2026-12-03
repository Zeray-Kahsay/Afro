import { baseApi } from "@/api/baseApi";

export interface PropertyConfigurationOption {
    id: string;
    code: string;
    name: string;
    displayOrder: number;
}

export const propertyConfigurationApi = baseApi.injectEndpoints({
    endpoints: (builder) => ({
        getActivePropertyTypes: builder.query<
            PropertyConfigurationOption[],
            void
        >({
            query: () => "/property-types/active",
            providesTags: ["PropertyConfigurations"],
        }),

        getActivePropertyPurposes: builder.query<
            PropertyConfigurationOption[],
            void
        >({
            query: () => "/property-purposes/active",
            providesTags: ["PropertyConfigurations"],
        }),
    }),
});

export const {
    useGetActivePropertyTypesQuery,
    useGetActivePropertyPurposesQuery,
} = propertyConfigurationApi;