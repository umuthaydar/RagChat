"use client";

import { useEffect } from "react";
import { Button } from "@/components/ui/button";
import { AlertTriangle } from "lucide-react";

export default function Error({
    error,
    reset,
}: {
    error: Error & { digest?: string };
    reset: () => void;
}) {
    useEffect(() => {
        console.error(error);
    }, [error]);

    return (
        <div className="flex h-full flex-col items-center justify-center space-y-4 text-center">
            <div className="flex h-20 w-20 items-center justify-center rounded-full bg-red-100">
                <AlertTriangle className="h-10 w-10 text-red-600" />
            </div>
            <div className="space-y-2">
                <h2 className="text-2xl font-bold tracking-tight text-gray-900">
                    Something went wrong!
                </h2>
                <p className="text-gray-500">
                    An unexpected error occurred while processing your request.
                </p>
            </div>
            <div className="space-x-4">
                <Button onClick={() => reset()} variant="outline">
                    Try Again
                </Button>
                <Button onClick={() => window.location.reload()}>
                    Refresh Page
                </Button>
            </div>
        </div>
    );
}