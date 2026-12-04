import { LISTING_STATUSES, type ListingStatus } from "../types/property";

interface Props {
    status: ListingStatus;
}

const statusStyles: Record<ListingStatus, string> = {
    [LISTING_STATUSES.Draft]:
        "bg-slate-100 text-slate-700",

    [LISTING_STATUSES.Published]:
        "bg-green-100 text-green-700",

    [LISTING_STATUSES.Reserved]:
        "bg-amber-100 text-amber-700",

    [LISTING_STATUSES.Sold]:
        "bg-blue-100 text-blue-700",

    [LISTING_STATUSES.Rented]:
        "bg-purple-100 text-purple-700",

    [LISTING_STATUSES.Archived]:
        "bg-red-100 text-red-700",
};

const statusLabels: Record<ListingStatus, string> = {
    [LISTING_STATUSES.Draft]: "Draft",
    [LISTING_STATUSES.Published]: "Published",
    [LISTING_STATUSES.Reserved]: "Reserved",
    [LISTING_STATUSES.Sold]: "Sold",
    [LISTING_STATUSES.Rented]: "Rented",
    [LISTING_STATUSES.Archived]: "Archived",
};

export function PropertyStatusBadge({ status }: Props) {
    return (
        <span
            className={`inline-flex items-center rounded-full px-3 py-1 text-xs font-semibold ${statusStyles[status]}`}
        >
            {statusLabels[status] ?? "Unknown"}
        </span>
    );
}