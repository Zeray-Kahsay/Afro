interface Props {
    page: number;
    hasPrevious: boolean;
    hasNext: boolean;
    isLoading: boolean;
    onPrevious: () => void;
    onNext: () => void;
}

export function PropertyPagination({
    page,
    hasPrevious,
    hasNext,
    isLoading,
    onPrevious,
    onNext,
}: Props) {
    return (
        <div className="flex flex-col gap-4 rounded-xl border border-slate-200 bg-white px-5 py-4 sm:flex-row sm:items-center sm:justify-between">

            <p className="text-sm text-slate-500">
                Page <span className="font-semibold text-slate-900">{page}</span>
            </p>

            <div className="flex items-center gap-2">

                <button
                    type="button"
                    onClick={onPrevious}
                    disabled={!hasPrevious || isLoading}
                    className="rounded-lg border border-slate-200 px-4 py-2 text-sm font-medium text-slate-700 transition hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-40"
                >
                    Previous
                </button>

                <button
                    type="button"
                    onClick={onNext}
                    disabled={!hasNext || isLoading}
                    className="rounded-lg bg-indigo-600 px-4 py-2 text-sm font-medium text-white transition hover:bg-indigo-700 disabled:cursor-not-allowed disabled:opacity-40"
                >
                    Next
                </button>

            </div>

        </div>
    );
}