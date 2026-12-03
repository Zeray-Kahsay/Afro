import { z } from "zod";

const guidSchema = z.string().regex(
    /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$/,
    "Please select a valid configuration"
);

export const createPropertySchema = z.object({
    ownerId: z.uuid({
        message: "Please select a valid property owner",
    }),

    title: z.string()
        .trim()
        .min(3, "Title must be at least 3 characters long")
        .max(150, "Title must be at most 150 characters long"),

    description: z.string()
        .trim()
        .min(10, "Description must be at least 10 characters long")
        .max(5000, "Description must be at most 5000 characters long"),

    price: z.number({
        error: "Price is required",
    })
        .positive("Price must be greater than zero"),

    propertyPurposeId: guidSchema.refine(
    (value) => value.length > 0,
    "Please select a property purpose"
),

propertyTypeId: guidSchema.refine(
    (value) => value.length > 0,
    "Please select a property type"
),


    bedrooms: z.number()
        .int("Bedrooms must be a whole number")
        .min(0, "Bedrooms cannot be negative")
        .nullable()
        .optional(),

    bathrooms: z.number()
        .int("Bathrooms must be a whole number")
        .min(0, "Bathrooms cannot be negative")
        .nullable()
        .optional(),

    area: z.number()
        .positive("Area must be greater than zero")
        .nullable()
        .optional(),

    country: z.string()
        .trim()
        .min(2, "Country must be at least 2 characters")
        .max(100),

    city: z.string()
        .trim()
        .min(2, "City must be at least 2 characters")
        .max(100),

    addressLine: z.string()
        .trim()
        .max(200)
        .nullable()
        .optional(),
});

export type CreatePropertyFormValues = z.infer<
    typeof createPropertySchema
>;