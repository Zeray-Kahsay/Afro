import z from "zod";

export const propertyPurposeValues = ['Sale', 'Rent'] as const;

export const propertyTypeValues = ['Apartment', 'House', 'Villa', 'Land', 'Commercial', 'studio'] as const;

export const createPropertySchema = z.object({
  ownerId: z.string().uuid({ message: 'Please select a valid property owner' }),
  title: z
        .string().min(3, { message: 'Title must be at least 3 characters long' })
        .max(150, { message: 'Title must be at most 150 characters long' }),
  description: z
        .string()
        .min(10, { message: 'Description must be at least 10 characters long' })
        .max(5000, { message: 'Description must be at most 5000 characters long' }),
  price: z
    .number({
        error: "Price is required and must be a number",
    })
    .positive({ message: 'Price must be a positive number' }),
  purpose: z
    .enum(propertyPurposeValues, {
        error: "Please select a property purpose",
    }),
  type: z.enum(propertyTypeValues, {
    error: "Please select a property type",
  }),
  bedrooms: z
    .number()
    .int("Bedrooms must be a whole number")
    .min(0, { message: 'Bedrooms must be a non-negative number' })
    .nullable()
    .optional(),
  bathrooms: z
    .number()
    .int("Bathrooms must be a whole number")
    .min(0, { message: 'Bathrooms must be a non-negative number' })
    .nullable()
    .optional(),
  area: z
    .number()
    .positive({ message: 'Area must be a positive number' })
    .nullable()
    .optional(),
  country: z
    .string()
    .trim()
    .min(2, { message: 'Country must be at least 2 characters long' })
    .max(100, { message: 'Country must be at most 100 characters long' }),
  city: z
    .string()
    .trim()
    .min(2, { message: 'City must be at least 2 characters long' })
    .max(100, { message: 'City must be at most 100 characters long' }),
  addressLine: z
    .string()
    .trim()
    .max(200, { message: 'Address line must be at most 200 characters long' })
    .nullable()
    .optional()  
}).superRefine((property, ctx) => {
    const requiresBedroomsAndBathrooms = 
     property.type === 'Apartment' || property.type === 'House' || property.type === 'Villa' || property.type === 'studio';

     if (requiresBedroomsAndBathrooms) {
        if (property.bedrooms == null){
            ctx.addIssue({
                code: "custom",
                path: ["bedrooms"],
                message: "Bedrooms are required for this property type"
            });
        }
        if (property.bathrooms == null){
            ctx.addIssue({
                code: "custom",
                path: ["bathrooms"],
                message: "Bathrooms are required for this property type"
            });
        }

        if (property.type === 'Land'){
            if (property.bedrooms != null){
                ctx.addIssue({
                    code: "custom",
                    path: ["bedrooms"],
                    message: "Bedrooms are not allowed for Land property type"
                });
            }
            if (property.bathrooms != null){
                ctx.addIssue({
                    code: "custom",
                    path: ["bathrooms"],
                    message: "Bathrooms are not allowed for Land property type"
                });
            }
        }
     }
});

export type CreatePropertyFormValues = z.infer<typeof createPropertySchema>;