import {
    LISTING_STATUSES,
    type ListingStatus,
    type SearchPropertiesParams,
} from "../types/property";

import type { PropertyConfigurationOption } from
    "@/features/property-configurations/api/propertyConfigurationApi";

interface Props {
    filters: SearchPropertiesParams;
    propertyTypes: PropertyConfigurationOption[];
    propertyPurposes: PropertyConfigurationOption[];
    onChange: (filters: SearchPropertiesParams) => void;
    onReset: () => void;
}

const inputClass =
    "w-full rounded-lg border border-slate-200 bg-white px-3 py-2.5 text-sm outline-none transition focus:border-indigo-500 focus:ring-2 focus:ring-indigo-100";

export function PropertyFilters({
    filters,
    propertyTypes,
    propertyPurposes,
    onChange,
    onReset,
}: Props) {

    const updateFilter = <K extends keyof SearchPropertiesParams>(
        key: K,
        value: SearchPropertiesParams[K]
    ) => {
        onChange({
            ...filters,
            [key]: value,
        });
    };

    return (
        <section className="rounded-xl border border-slate-200 bg-white p-5 shadow-sm">

            <div className="mb-5 flex items-center justify-between">
                <h2 className="font-semibold text-slate-900">
                    Search & Filters
                </h2>

                <button
                    type="button"
                    onClick={onReset}
                    className="text-sm font-medium text-indigo-600 hover:text-indigo-700"
                >
                    Clear filters
                </button>
            </div>

            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4">

                {/* SEARCH */}

                <div className="sm:col-span-2">
                    <label className="mb-1.5 block text-sm font-medium text-slate-700">
                        Search
                    </label>

                    <input
                        type="search"
                        value={filters.search ?? ""}
                        onChange={(e) =>
                            updateFilter("search", e.target.value)
                        }
                        placeholder="Search by property title or description..."
                        className={inputClass}
                    />
                </div>

                {/* PROPERTY TYPE */}

                <div>
                    <label className="mb-1.5 block text-sm font-medium text-slate-700">
                        Property Type
                    </label>

                    <select
                        value={filters.propertyTypeId ?? ""}
                        onChange={(e) =>
                            updateFilter(
                                "propertyTypeId",
                                e.target.value || undefined
                            )
                        }
                        className={inputClass}
                    >
                        <option value="">All property types</option>

                        {propertyTypes.map((type) => (
                            <option key={type.id} value={type.id}>
                                {type.name}
                            </option>
                        ))}
                    </select>
                </div>

                {/* PROPERTY PURPOSE */}

                <div>
                    <label className="mb-1.5 block text-sm font-medium text-slate-700">
                        Property Purpose
                    </label>

                    <select
                        value={filters.propertyPurposeId ?? ""}
                        onChange={(e) =>
                            updateFilter(
                                "propertyPurposeId",
                                e.target.value || undefined
                            )
                        }
                        className={inputClass}
                    >
                        <option value="">All purposes</option>

                        {propertyPurposes.map((purpose) => (
                            <option key={purpose.id} value={purpose.id}>
                                {purpose.name}
                            </option>
                        ))}
                    </select>
                </div>

                {/* STATUS */}

                <div>
                    <label className="mb-1.5 block text-sm font-medium text-slate-700">
                        Listing Status
                    </label>

                    <select
                        value={filters.status ?? ""}
                        onChange={(e) =>
                            updateFilter(
                                "status",
                                e.target.value
                                    ? Number(e.target.value) as ListingStatus
                                    : undefined
                            )
                        }
                        className={inputClass}
                    >
                        <option value="">All statuses</option>

                        <option value={LISTING_STATUSES.Draft}>Draft</option>
                        <option value={LISTING_STATUSES.Published}>Published</option>
                        <option value={LISTING_STATUSES.Reserved}>Reserved</option>
                        <option value={LISTING_STATUSES.Sold}>Sold</option>
                        <option value={LISTING_STATUSES.Rented}>Rented</option>
                        <option value={LISTING_STATUSES.Archived}>Archived</option>
                    </select>
                </div>

                {/* CITY */}

                <div>
                    <label className="mb-1.5 block text-sm font-medium text-slate-700">
                        City
                    </label>

                    <input
                        value={filters.city ?? ""}
                        onChange={(e) =>
                            updateFilter("city", e.target.value)
                        }
                        placeholder="Enter city"
                        className={inputClass}
                    />
                </div>

                {/* MIN PRICE */}

                <div>
                    <label className="mb-1.5 block text-sm font-medium text-slate-700">
                        Minimum Price
                    </label>

                    <input
                        type="number"
                        min="0"
                        value={filters.minPrice ?? ""}
                        onChange={(e) =>
                            updateFilter(
                                "minPrice",
                                e.target.value === ""
                                    ? undefined
                                    : Number(e.target.value)
                            )
                        }
                        placeholder="Minimum price"
                        className={inputClass}
                    />
                </div>

                {/* MAX PRICE */}

                <div>
                    <label className="mb-1.5 block text-sm font-medium text-slate-700">
                        Maximum Price
                    </label>

                    <input
                        type="number"
                        min="0"
                        value={filters.maxPrice ?? ""}
                        onChange={(e) =>
                            updateFilter(
                                "maxPrice",
                                e.target.value === ""
                                    ? undefined
                                    : Number(e.target.value)
                            )
                        }
                        placeholder="Maximum price"
                        className={inputClass}
                    />
                </div>

            </div>

        </section>
    );
}