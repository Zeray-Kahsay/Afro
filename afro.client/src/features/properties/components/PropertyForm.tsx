import { useEffect, useState } from "react";

import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";

import { createPropertySchema, type CreatePropertyFormValues } from "../validation/createPropertySchema";

import type { CreatePropertyRequest } from "../types/createPropertyRequest";

import { useCreatePropertyMutation } from "../api/propertyApi";

import {
    useGetActivePropertyTypesQuery,
    useGetActivePropertyPurposesQuery,
} from "@/features/property-configurations/api/propertyConfigurationApi";

import {
    useGetOwnersQuery,
} from "@/features/owners/api/ownerApi";

import { OwnerStatusFilter } from "@/features/owners/types/OwnerStatusFilter";
import { useNavigate } from "react-router-dom";

const inputClass =
    "w-full rounded-xl border border-slate-200 bg-white px-4 py-3 text-sm outline-none transition focus:border-indigo-500 focus:ring-2 focus:ring-indigo-100";

const labelClass =
    "mb-2 block text-sm font-medium text-slate-700";

const errorClass =
    "mt-1 text-sm text-red-600";

const defaultValues: CreatePropertyFormValues = {
    ownerId: "",
    title: "",
    description: "",
    price: 0,
    propertyPurposeId: "",
    propertyTypeId: "",
    bedrooms: null,
    bathrooms: null,
    area: null,
    country: "Ethiopia",
    city: "",
    addressLine: "",
};

export function PropertyForm() {
    const [ownerSearch, setOwnerSearch] = useState("");
    const [debouncedOwnerSearch, setDebouncedOwnerSearch] = useState("");

    const [successMessage, setSuccessMessage] = useState("");
    const navigate = useNavigate();

    const [createProperty, {
        isLoading: isCreating,
        error: createError,
    }] = useCreatePropertyMutation();

    
    const {
        data: propertyTypes = [],
        isLoading: isLoadingTypes,
        isError: isTypesError,
        refetch: refetchTypes,
    } = useGetActivePropertyTypesQuery();
    
    console.log("Property types: ", propertyTypes);

    const {
        data: propertyPurposes = [],
        isLoading: isLoadingPurposes,
        isError: isPurposesError,
        refetch: refetchPurposes,
    } = useGetActivePropertyPurposesQuery();

    console.log("Property purposes: ", propertyPurposes);

    const {
        data: ownersResponse,
        isLoading: isLoadingOwners,
        isFetching: isFetchingOwners,
        isError: isOwnersError,
    } = useGetOwnersQuery({
        search: debouncedOwnerSearch || undefined,
        status: OwnerStatusFilter.Active,
        pageSize: 20,
    });

    const owners = ownersResponse?.items ?? [];

    const form = useForm<CreatePropertyFormValues>({
        resolver: zodResolver(createPropertySchema),
        defaultValues,
    });

    // For debugging 
    useEffect(() => {
    const subscription = form.watch((values) => {
        console.log("PROPERTY FORM VALUES:", {
            ownerId: values.ownerId,
            propertyPurposeId: values.propertyPurposeId,
            propertyTypeId: values.propertyTypeId,
        });
    });

    return () => subscription.unsubscribe();
}, [form]);

    const selectedPropertyTypeId = form.watch("propertyTypeId");

    const selectedPropertyType = propertyTypes.find(
        (type) => type.id === selectedPropertyTypeId
    );

    const requiresBedroomsAndBathrooms =
        selectedPropertyType?.code === "HOUSE" ||
        selectedPropertyType?.code === "APARTMENT" ||
        selectedPropertyType?.code === "GUEST_HOUSE";

    const isLand = selectedPropertyType?.code === "LAND";

    // Debounce owner search to avoid making an API request
    // for every character typed.
    useEffect(() => {
        const timer = setTimeout(() => {
            setDebouncedOwnerSearch(ownerSearch.trim());
        }, 350);

        return () => clearTimeout(timer);
    }, [ownerSearch]);

    // Clear property details when Land is selected.
    useEffect(() => {
        if (isLand) {
            form.setValue("bedrooms", null);
            form.setValue("bathrooms", null);
        }
    }, [isLand, form]);

    const handleSubmit = async (
        values: CreatePropertyFormValues
    ) => {

        setSuccessMessage("");

        if (!selectedPropertyType) {
            form.setError("propertyTypeId", {
                type: "manual",
                message: "Please select a property type",
            });

            return;
        }

        if (requiresBedroomsAndBathrooms) {

            if (values.bedrooms == null) {
                form.setError("bedrooms", {
                    type: "manual",
                    message: "Bedrooms are required",
                });

                return;
            }

            if (values.bathrooms == null) {
                form.setError("bathrooms", {
                    type: "manual",
                    message: "Bathrooms are required",
                });

                return;
            }
        }

        

        const request: CreatePropertyRequest = {
            ownerId: values.ownerId,
            title: values.title,
            description: values.description,
            price: values.price,

            propertyPurposeId: values.propertyPurposeId,
            propertyTypeId: values.propertyTypeId,

            bedrooms: isLand ? null : values.bedrooms ?? null,
            bathrooms: isLand ? null : values.bathrooms ?? null,

            area: values.area ?? null,

            country: values.country,
            city: values.city,
            addressLine: values.addressLine || null,
        };

        try {

            await createProperty(request).unwrap();

            setSuccessMessage("Property created successfully.");

            form.reset(defaultValues);
            setOwnerSearch("");
            setDebouncedOwnerSearch("");
            navigate("/properties");

        } catch (error) {

            console.error("Create property failed:", error);

        }
    };

    

    const isConfigurationLoading =
        isLoadingTypes || isLoadingPurposes;

    const isFormDisabled =
        isCreating || isConfigurationLoading ||
        isTypesError || isPurposesError;

    return (
        <div className="mx-auto max-w-5xl">

            <div className="mb-8">
                <h1 className="text-2xl font-semibold text-slate-900">
                    Create Property
                </h1>

                <p className="mt-2 text-sm text-slate-500">
                    Add a new property listing to your inventory.
                </p>
            </div>

            <form
                 onSubmit={form.handleSubmit(
        async (values) => {
            console.log("ZOD VALIDATION PASSED:", values);
            await handleSubmit(values);
        },
        (errors) => {
            console.error("ZOD VALIDATION FAILED:", errors);
            console.log("ALL FORM VALUES:", form.getValues());
        }
    )}
    className="space-y-8"
            >

                {/* OWNER INFORMATION */}

                <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm">

                    <h2 className="mb-6 text-lg font-semibold text-slate-900">
                        Owner Information
                    </h2>

                    <div>
                        <label className={labelClass}>
                            Search Owner
                        </label>

                        <input
                            type="search"
                            value={ownerSearch}
                            onChange={(event) =>
                                setOwnerSearch(event.target.value)
                            }
                            placeholder="Search by owner name or phone number..."
                            className={inputClass}
                        />
                    </div>

                    <div className="mt-4">

                        <label className={labelClass}>
                            Select Property Owner
                        </label>

                        <select
                            {...form.register("ownerId")}
                            className={inputClass}
                            disabled={isLoadingOwners || isOwnersError}
                        >
                            <option value="">
                                Select an owner
                            </option>

                            {owners.map((owner) => (
                                <option
                                    key={owner.id}
                                    value={owner.id}
                                >
                                    {owner.fullName} — {owner.phoneNumber}
                                </option>
                            ))}
                        </select>

                        {form.formState.errors.ownerId && (
                            <p className={errorClass}>
                                {form.formState.errors.ownerId.message}
                            </p>
                        )}

                        {isFetchingOwners && (
                            <p className="mt-2 text-xs text-slate-500">
                                Searching owners...
                            </p>
                        )}

                        {isOwnersError && (
                            <p className={errorClass}>
                                Unable to load owners. Please try again.
                            </p>
                        )}

                        {!isLoadingOwners &&
                            !isOwnersError &&
                            owners.length === 0 && (
                                <p className="mt-2 text-sm text-slate-500">
                                    No active owners found.
                                </p>
                            )}

                    </div>

                </section>

                {/* PROPERTY INFORMATION */}

                <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm">

                    <h2 className="mb-6 text-lg font-semibold text-slate-900">
                        Property Information
                    </h2>

                    <div className="space-y-5">

                        <div>
                            <label className={labelClass}>
                                Property Title
                            </label>

                            <input
                                {...form.register("title")}
                                placeholder="e.g. Modern House in Bole"
                                className={inputClass}
                            />

                            {form.formState.errors.title && (
                                <p className={errorClass}>
                                    {form.formState.errors.title.message}
                                </p>
                            )}
                        </div>

                        <div>
                            <label className={labelClass}>
                                Description
                            </label>

                            <textarea
                                {...form.register("description")}
                                rows={5}
                                placeholder="Describe the property..."
                                className={inputClass}
                            />

                            {form.formState.errors.description && (
                                <p className={errorClass}>
                                    {form.formState.errors.description.message}
                                </p>
                            )}
                        </div>

                        <div>
                            <label className={labelClass}>
                                Price
                            </label>

                            <input
                                type="number"
                                step="0.01"
                                {...form.register("price", {
                                    valueAsNumber: true,
                                })}
                                placeholder="Enter property price"
                                className={inputClass}
                            />

                            {form.formState.errors.price && (
                                <p className={errorClass}>
                                    {form.formState.errors.price.message}
                                </p>
                            )}
                        </div>

                    </div>

                </section>

                {/* CLASSIFICATION */}

                <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm">

                    <h2 className="mb-6 text-lg font-semibold text-slate-900">
                        Property Classification
                    </h2>

                    <div className="grid gap-5 md:grid-cols-2">

                        <div>
                            <label className={labelClass}>
                                Property Purpose
                            </label>

                            <select
                                {...form.register("propertyPurposeId")}
                                className={inputClass}
                                disabled={isFormDisabled}
                            >
                                <option value="">
                                    Select property purpose
                                </option>

                                {propertyPurposes.map((purpose) => (
                                    <option
                                        key={purpose.id}
                                        value={purpose.id}
                                    >
                                        {purpose.name}
                                    </option>
                                ))}
                            </select>

                            {form.formState.errors.propertyPurposeId && (
                                <p className={errorClass}>
                                    {form.formState.errors.propertyPurposeId.message}
                                </p>
                            )}

                            {isPurposesError && (
                                <p className={errorClass}>
                                    Unable to load property purposes.
                                </p>
                            )}
                        </div>

                        <div>
                            <label className={labelClass}>
                                Select property Type
                            </label>

                            <select
                                {...form.register("propertyTypeId")}
                                className={inputClass}
                                disabled={isFormDisabled}
                            >
                                <option value="">
                                    Select property type
                                </option>

                                {propertyTypes.map((type) => (
                                    <option
                                        key={type.id}
                                        value={type.id}
                                    >
                                        {type.name}
                                    </option>
                                ))}
                            </select>

                            {form.formState.errors.propertyTypeId && (
                                <p className={errorClass}>
                                    {form.formState.errors.propertyTypeId.message}
                                </p>
                            )}

                            {isTypesError && (
                                <p className={errorClass}>
                                    Unable to load property types.
                                </p>
                            )}
                        </div>

                    </div>

                    {isConfigurationLoading && (
                        <p className="mt-4 text-sm text-slate-500">
                            Loading property configurations...
                        </p>
                    )}

                    {(isTypesError || isPurposesError) && (
                        <div className="mt-4 flex flex-wrap items-center gap-3">
                            <p className="text-sm text-red-600">
                                Configuration data could not be loaded.
                            </p>

                            <button
                                type="button"
                                onClick={() => {
                                    refetchTypes();
                                    refetchPurposes();
                                }}
                                className="text-sm font-medium text-indigo-600 hover:underline"
                            >
                                Retry
                            </button>
                        </div>
                    )}

                </section>

                {/* PROPERTY DETAILS */}

                <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm">

                    <h2 className="mb-2 text-lg font-semibold text-slate-900">
                        Property Details
                    </h2>

                    <p className="mb-6 text-sm text-slate-500">
                        Additional information about the property.
                    </p>

                    {isLand ? (
                        <div className="rounded-lg bg-slate-50 p-4 text-sm text-slate-600">
                            Bedrooms and bathrooms are not applicable to land listings.
                        </div>
                    ) : (
                        <div className="grid gap-5 md:grid-cols-3">

                            <div>
                                <label className={labelClass}>
                                    Bedrooms
                                    {requiresBedroomsAndBathrooms && " *"}
                                </label>

                                <input
                                    type="number"
                                    min={0}
                                    {...form.register("bedrooms", {
                                        setValueAs: (value) =>
                                            value === "" ? null : Number(value),
                                    })}
                                    className={inputClass}
                                />

                                {form.formState.errors.bedrooms && (
                                    <p className={errorClass}>
                                        {form.formState.errors.bedrooms.message}
                                    </p>
                                )}
                            </div>

                            <div>
                                <label className={labelClass}>
                                    Bathrooms
                                    {requiresBedroomsAndBathrooms && " *"}
                                </label>

                                <input
                                    type="number"
                                    min={0}
                                    {...form.register("bathrooms", {
                                        setValueAs: (value) =>
                                            value === "" ? null : Number(value),
                                    })}
                                    className={inputClass}
                                />

                                {form.formState.errors.bathrooms && (
                                    <p className={errorClass}>
                                        {form.formState.errors.bathrooms.message}
                                    </p>
                                )}
                            </div>


                        </div>
                    )}

                            <div className="mt-5 w-1/2">
                                <label className={labelClass}>
                                    Area (m²)
                                </label>

                                <input
                                    type="number"
                                    step="0.01"
                                    min={0}
                                    {...form.register("area", {
                                        setValueAs: (value) =>
                                            value === "" ? null : Number(value),
                                    })}
                                    className={inputClass}
                                />

                                {form.formState.errors.area && (
                                    <p className={errorClass}>
                                        {form.formState.errors.area.message}
                                    </p>
                                )}
                            </div>
                </section>

                {/* LOCATION */}

                <section className="rounded-xl border border-slate-200 bg-white p-6 shadow-sm">

                    <h2 className="mb-6 text-lg font-semibold text-slate-900">
                        Property Location
                    </h2>

                    <div className="grid gap-5 md:grid-cols-2">

                        <div>
                            <label className={labelClass}>
                                Country
                            </label>

                            <input
                                {...form.register("country")}
                                className={inputClass}
                            />

                            {form.formState.errors.country && (
                                <p className={errorClass}>
                                    {form.formState.errors.country.message}
                                </p>
                            )}
                        </div>

                        <div>
                            <label className={labelClass}>
                                City
                            </label>

                            <input
                                {...form.register("city")}
                                placeholder="e.g. Addis Ababa"
                                className={inputClass}
                            />

                            {form.formState.errors.city && (
                                <p className={errorClass}>
                                    {form.formState.errors.city.message}
                                </p>
                            )}
                        </div>

                        <div className="md:col-span-2">
                            <label className={labelClass}>
                                Address
                            </label>

                            <input
                                {...form.register("addressLine")}
                                placeholder="Street, area, neighborhood..."
                                className={inputClass}
                            />
                        </div>

                    </div>

                </section>

                {/* SUBMISSION */}

                {successMessage && (
                    <div className="rounded-lg border border-green-200 bg-green-50 p-4 text-sm text-green-700">
                        {successMessage}
                    </div>
                )}

                {createError && (
                    <div className="rounded-lg border border-red-200 bg-red-50 p-4 text-sm text-red-700">
                        Property creation failed. Please check your information and try again.
                    </div>
                )}

                <div className="flex justify-end gap-3">

                    <button
                        type="button"
                        onClick={() => form.reset(defaultValues)}
                        disabled={isCreating}
                        className="rounded-xl border border-slate-200 px-6 py-3 text-sm font-medium text-slate-700 hover:bg-slate-50 disabled:opacity-50"
                    >
                        Reset
                    </button>

                    <button
                        type="submit"
                        disabled={isFormDisabled}
                        className="rounded-xl bg-indigo-600 px-8 py-3 text-sm font-semibold text-white transition hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-50"
                    >
                        {isCreating ? "Creating Property..." : "Create Property"}
                    </button>

                </div>

            </form>

        </div>
    );
}