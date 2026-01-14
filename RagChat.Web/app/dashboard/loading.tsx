export default function DashboardLoading() {
    return (
        <div className="space-y-6 p-1">
            <div className="flex items-center justify-between">
                <div className="space-y-2">
                    <div className="h-8 w-[200px] animate-pulse rounded-md bg-gray-200" />
                    <div className="h-4 w-[300px] animate-pulse rounded-md bg-gray-200" />
                </div>
                <div className="h-10 w-[120px] animate-pulse rounded-md bg-gray-200" />
            </div>

            <div className="grid gap-6 md:grid-cols-2 lg:grid-cols-3">
                {[...Array(3)].map((_, i) => (
                    <div
                        key={i}
                        className="flex h-[180px] flex-col justify-between rounded-xl border border-gray-200 p-6 shadow-sm"
                    >
                        <div className="space-y-2">
                            <div className="h-5 w-[140px] animate-pulse rounded bg-gray-200" />
                            <div className="h-4 w-full animate-pulse rounded bg-gray-100" />
                            <div className="h-4 w-[80%] animate-pulse rounded bg-gray-100" />
                        </div>
                        <div className="h-9 w-full animate-pulse rounded-md bg-gray-100" />
                    </div>
                ))}
            </div>

            <div className="rounded-xl border border-gray-200 bg-white shadow-sm">
                <div className="border-b border-gray-100 p-4">
                    <div className="h-6 w-[150px] animate-pulse rounded bg-gray-200" />
                </div>
                <div className="p-4 space-y-4">
                    {[...Array(5)].map((_, i) => (
                        <div key={i} className="flex items-center space-x-4">
                            <div className="h-10 w-10 animate-pulse rounded-full bg-gray-200" />
                            <div className="space-y-2 flex-1">
                                <div className="h-4 w-[30%] animate-pulse rounded bg-gray-200" />
                                <div className="h-3 w-[20%] animate-pulse rounded bg-gray-100" />
                            </div>
                        </div>
                    ))}
                </div>
            </div>
        </div>
    );
}
