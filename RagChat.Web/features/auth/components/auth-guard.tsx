"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { APP_ROUTES } from "@/lib/routes";
import { useAuthStore } from "@/store/use-auth-store";
import { useNotificationStore } from "@/store/use-notification-store";

export default function AuthGuard({ children }: { children: React.ReactNode }) {
  const router = useRouter();

  const { isAuthenticated, accessToken } = useAuthStore();

  const [isMounted, setIsMounted] = useState(false);

  useEffect(() => {
    setIsMounted(true);
  }, []);

  useEffect(() => {
    if (isMounted) {
      if (!isAuthenticated || !accessToken) {
        router.push(APP_ROUTES.LOGIN);
      } else {
        useNotificationStore.getState().connect(accessToken);
      }
    }
  }, [isAuthenticated, accessToken, router, isMounted]);

  if (!isMounted || !isAuthenticated || !accessToken) {
    return (
      <div className="flex items-center justify-center h-screen bg-gray-50">
        <div className="flex flex-col items-center gap-2">
          <div className="h-8 w-8 animate-spin rounded-full border-4 border-primary border-t-transparent" />
          <p className="text-sm text-gray-500 font-medium">Security check...</p>
        </div>
      </div>
    );
  }

  return <>{children}</>;
}