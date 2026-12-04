import { useEffect, useMemo, useState } from "react";

import {
    useGetActivePropertyTypesQuery,
    useGetActivePropertyPurposesQuery,
} from "@/features/property-configurations/api/propertyConfigurationApi";

import {
    useSearchPropertiesQuery,
} from "../api/propertyApi";

import type {
    SearchPropertiesParams,
} from "../types/property";

import { PropertyFilters } from "../components/PropertyFilters";
import { PropertyTable } from "../components/PropertyTable";
import { PropertyPagination } from "../components/PropertyPagination";
import {  Link } from "react-router";

interface Cursor {
    createdAtUtc: string;
    id: string;
}

const PAGE_SIZE = 20;

const initialFilters: SearchPropertiesParams = {
    pageSize: PAGE_SIZE,
};

export function PropertiesPage() {

    const [filters, setFilters] =
        useState<SearchPropertiesParams>(initialFilters);

    const [searchInput, setSearchInput] = useState("");

    const [debouncedSearch, setDebouncedSearch] = useState("");

    const [currentCursor, setCurrentCursor] =
        useState<Cursor | null>(null);

    const [cursorHistory, setCursorHistory] =
        useState<(Cursor | null)[]>([]);

    // DEBOUNCED SEARCH

    useEffect(() => {
        const timer = setTimeout(() => {
            setDebouncedSearch(searchInput.trim());
        }, 400);

        return () => clearTimeout(timer);
    }, [searchInput]);

    // PROPERTY CONFIGURATIONS

    const {
        data: propertyTypes = [],
        isLoading: isLoadingTypes,
    } = useGetActivePropertyTypesQuery();

    const {
        data: propertyPurposes = [],
        isLoading: isLoadingPurposes,
    } = useGetActivePropertyPurposesQuery();

    // QUERY PARAMETERS

    const queryParams = useMemo<SearchPropertiesParams>(() => {

        const {
            search: _search,
            cursorCreateAtUtc: _cursorDate,
            cursorId: _cursorId,
            ...activeFilters
        } = filters;

        return {
            ...activeFilters,

            search: debouncedSearch || undefined,

            cursorCreateAtUtc:
                currentCursor?.createdAtUtc,

            cursorId:
                currentCursor?.id,

            pageSize: PAGE_SIZE,
        };

    }, [filters, debouncedSearch, currentCursor]);

    // FETCH PROPERTIES

    const {
        data,
        isLoading,
        isFetching,
        isError,
        error,
        refetch,
    } = useSearchPropertiesQuery(queryParams);

    const properties = data?.properties ?? [];

    const hasNext =
        Boolean(data?.nextCursorCreatedAtUtc && data?.nextCursorId);

    const hasPrevious = cursorHistory.length > 0;

    const isConfigurationLoading =
        isLoadingTypes || isLoadingPurposes;

    // RESET PAGINATION

    const resetPagination = () => {
        setCurrentCursor(null);
        setCursorHistory([]);
    };

    // UPDATE FILTERS

    const handleFilterChange = (
        nextFilters: SearchPropertiesParams
    ) => {
        setFilters({
            ...nextFilters,
            pageSize: PAGE_SIZE,
        });

        resetPagination();
    };

    // CLEAR FILTERS

    const handleResetFilters = () => {
        setFilters(initialFilters);
        setSearchInput("");
        setDebouncedSearch("");
        resetPagination();
    };

    // RESET CURSOR WHEN DEBOUNCED SEARCH CHANGES

    useEffect(() => {
        resetPagination();
    }, [debouncedSearch]);

    // NEXT PAGE

    const handleNext = () => {

        if (!hasNext || !data?.nextCursorCreatedAtUtc || !data.nextCursorId) {
            return;
        }

        setCursorHistory((previous) => [
            ...previous,
            currentCursor,
        ]);

        setCurrentCursor({
            createdAtUtc: data.nextCursorCreatedAtUtc,
            id: data.nextCursorId,
        });
    };

    // PREVIOUS PAGE

    const handlePrevious = () => {

        if (!hasPrevious) {
            return;
        }

        const previousHistory = [...cursorHistory];

        const previousCursor = previousHistory.pop() ?? null;

        setCursorHistory(previousHistory);
        setCurrentCursor(previousCursor);
    };

    // PAGE NUMBER

    const currentPage = cursorHistory.length + 1;

    return (
        <div className="mx-auto max-w-7xl space-y-6">

            {/* HEADER */}
          

            <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">

                <div>
                    <h1 className="text-2xl font-semibold text-slate-900">
                        Property Management
                    </h1>

                    <p className="mt-1 text-sm text-slate-500">
                        Manage and monitor your property listings.
                    </p>
                </div>
                  <Link 
                     to="/properties/create"
                     className="inline-flex items-center justify-center gap-2 rounded-xl bg-indigo-600 px-5 py-3 text-sm font-semibold text-white transition hover:bg-indigo-700"
                  >
                     <span className="text-lg">+</span> 
                        Create Property
                   </Link>

                {/* <button
                    type="button"
                    onClick={() => {
                        // Connect this to your existing Create Property route.
                    }}
                    className="rounded-xl bg-indigo-600 px-5 py-3 text-sm font-semibold text-white transition hover:bg-indigo-700"
                >
                    + Create Property
                </button> */}

            </div>

            {/* FILTERS */}

            <PropertyFilters
                filters={{
                    ...filters,
                    search: searchInput,
                }}
                propertyTypes={propertyTypes}
                propertyPurposes={propertyPurposes}
                onChange={(nextFilters) => {
                    setSearchInput(nextFilters.search ?? "");

                    const {
                        search: _search,
                        ...otherFilters
                    } = nextFilters;

                    handleFilterChange(otherFilters);
                }}
                onReset={handleResetFilters}
            />

            {/* CONFIGURATION LOADING */}

            {isConfigurationLoading && (
                <p className="text-sm text-slate-500">
                    Loading property filters...
                </p>
            )}

            {/* FETCHING INDICATOR */}

            {isFetching && !isLoading && (
                <div className="text-sm text-slate-500">
                    Updating property listings...
                </div>
            )}

            {/* ERROR */}

            {isError && (
                <div className="flex flex-col gap-3 rounded-xl border border-red-200 bg-red-50 p-5 sm:flex-row sm:items-center sm:justify-between">

                    <p className="text-sm text-red-700">
                        Unable to load properties. Please try again.
                    </p>

                    <button
                        type="button"
                        onClick={() => refetch()}
                        className="text-sm font-semibold text-red-700 hover:underline"
                    >
                        Retry
                    </button>

                </div>
            )}

            {/* PROPERTY TABLE */}

            {!isError && (
                <PropertyTable
                    properties={properties}
                    isLoading={isLoading}
                />
            )}

            {/* PAGINATION */}

            {!isError && !isLoading && (
                <PropertyPagination
                    page={currentPage}
                    hasPrevious={hasPrevious}
                    hasNext={hasNext}
                    isLoading={isFetching}
                    onPrevious={handlePrevious}
                    onNext={handleNext}
                />
            )}

        </div>
    );
}