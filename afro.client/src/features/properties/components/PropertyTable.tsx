import type { PropertySummary } from "../types/property";
import { PropertyStatusBadge } from "./PropertyStatusBadge";

interface Props {
    properties: PropertySummary[];
    isLoading: boolean;
}

function formatPrice(price: number) {
    return new Intl.NumberFormat("en-US", {
        maximumFractionDigits: 2,
    }).format(price);
}

function formatDate(date: string) {
    return new Intl.DateTimeFormat("en-GB", {
        day: "2-digit",
        month: "short",
        year: "numeric",
    }).format(new Date(date));
}

export function PropertyTable({ properties, isLoading }: Props) {

    if (isLoading) {
        return (
            <div className="rounded-xl border border-slate-200 bg-white p-12 text-center">
                <div className="mx-auto h-8 w-8 animate-spin rounded-full border-4 border-slate-200 border-t-indigo-600" />

                <p className="mt-4 text-sm text-slate-500">
                    Loading properties...
                </p>
            </div>
        );
    }

    if (properties.length === 0) {
        return (
            <div className="rounded-xl border border-slate-200 bg-white px-6 py-16 text-center">
                <h3 className="text-lg font-semibold text-slate-900">
                    No properties found
                </h3>

                <p className="mt-2 text-sm text-slate-500">
                    Try changing your search criteria or filters.
                </p>
            </div>
        );
    }

    return (
        <div className="overflow-hidden rounded-xl border border-slate-200 bg-white shadow-sm">

            {/* DESKTOP TABLE */}

            <div className="hidden overflow-x-auto lg:block">

                <table className="w-full text-left">

                    <thead className="border-b border-slate-200 bg-slate-50">
                        <tr>
                            <th className="px-5 py-4 text-xs font-semibold uppercase text-slate-500">
                                Property
                            </th>

                            <th className="px-5 py-4 text-xs font-semibold uppercase text-slate-500">
                                Owner
                            </th>

                            <th className="px-5 py-4 text-xs font-semibold uppercase text-slate-500">
                                Classification
                            </th>

                            <th className="px-5 py-4 text-xs font-semibold uppercase text-slate-500">
                                Price
                            </th>

                            <th className="px-5 py-4 text-xs font-semibold uppercase text-slate-500">
                                Location
                            </th>

                            <th className="px-5 py-4 text-xs font-semibold uppercase text-slate-500">
                                Status
                            </th>

                            <th className="px-5 py-4 text-xs font-semibold uppercase text-slate-500">
                                Created
                            </th>
                        </tr>
                    </thead>

                    <tbody className="divide-y divide-slate-100">

                        {properties.map((property) => (
                            <tr
                                key={property.id}
                                className="transition hover:bg-slate-50"
                            >

                                <td className="px-5 py-4">
                                    <div className="flex items-center gap-3">

                                        <div className="h-12 w-12 shrink-0 overflow-hidden rounded-lg bg-slate-100">
                                            {property.coverImageUrl ? (
                                                <img
                                                    src={property.coverImageUrl}
                                                    alt={property.title}
                                                    className="h-full w-full object-cover"
                                                />
                                            ) : (
                                                <div className="flex h-full items-center justify-center text-xs text-slate-400">
                                                    No image
                                                </div>
                                            )}
                                        </div>

                                        <div className="min-w-0">
                                            <p className="max-w-52 truncate text-sm font-semibold text-slate-900">
                                                {property.title}
                                            </p>

                                            <p className="mt-1 text-xs text-slate-500">
                                                {property.propertyType.name}
                                            </p>
                                        </div>

                                    </div>
                                </td>

                                <td className="px-5 py-4">
                                    <p className="text-sm font-medium text-slate-800">
                                        {property.ownerName}
                                    </p>

                                    <p className="mt-1 text-xs text-slate-500">
                                        {property.ownerPhoneNumber}
                                    </p>
                                </td>

                                <td className="px-5 py-4">
                                    <p className="text-sm text-slate-800">
                                        {property.propertyType.name}
                                    </p>

                                    <p className="mt-1 text-xs text-slate-500">
                                        {property.propertyPurpose.name}
                                    </p>
                                </td>

                                <td className="whitespace-nowrap px-5 py-4">
                                    <span className="text-sm font-semibold text-slate-900">
                                        {formatPrice(property.price)}
                                    </span>
                                </td>

                                <td className="px-5 py-4">
                                    <span className="text-sm text-slate-700">
                                        {property.city}
                                    </span>
                                </td>

                                <td className="px-5 py-4">
                                    <PropertyStatusBadge status={property.status} />
                                </td>

                                <td className="whitespace-nowrap px-5 py-4 text-sm text-slate-500">
                                    {formatDate(property.createdAtUtc)}
                                </td>

                            </tr>
                        ))}

                    </tbody>

                </table>

            </div>

            {/* MOBILE CARDS */}

            <div className="divide-y divide-slate-100 lg:hidden">

                {properties.map((property) => (
                    <article key={property.id} className="p-4">

                        <div className="flex gap-3">

                            <div className="h-20 w-20 shrink-0 overflow-hidden rounded-lg bg-slate-100">
                                {property.coverImageUrl ? (
                                    <img
                                        src={property.coverImageUrl}
                                        alt={property.title}
                                        className="h-full w-full object-cover"
                                    />
                                ) : (
                                    <div className="flex h-full items-center justify-center text-xs text-slate-400">
                                        No image
                                    </div>
                                )}
                            </div>

                            <div className="min-w-0 flex-1">

                                <h3 className="truncate font-semibold text-slate-900">
                                    {property.title}
                                </h3>

                                <p className="mt-1 text-sm text-slate-500">
                                    {property.city}
                                </p>

                                <p className="mt-2 font-semibold text-slate-900">
                                    {formatPrice(property.price)}
                                </p>

                            </div>

                        </div>

                        <div className="mt-4 flex flex-wrap items-center justify-between gap-3">

                            <div>
                                <p className="text-sm font-medium text-slate-800">
                                    {property.ownerName}
                                </p>

                                <p className="text-xs text-slate-500">
                                    {property.ownerPhoneNumber}
                                </p>
                            </div>

                            <PropertyStatusBadge status={property.status} />

                        </div>

                        <div className="mt-3 flex items-center justify-between border-t border-slate-100 pt-3 text-xs text-slate-500">
                            <span>
                                {property.propertyType.name} · {property.propertyPurpose.name}
                            </span>

                            <span>{formatDate(property.createdAtUtc)}</span>
                        </div>

                    </article>
                ))}

            </div>

        </div>
    );
}