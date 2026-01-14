"use client";

import { useState, useEffect } from "react";
import { usePathname, useRouter } from "next/navigation";
import { Menu, LogOut, User as UserIcon } from "lucide-react";

import { Sidebar } from "./sidebar";
import { Button } from "@/components/ui/button";
import {
  Sheet,
  SheetContent,
  SheetTrigger,
  SheetTitle,
  SheetDescription
} from "@/components/ui/sheet";
import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger
} from "@/components/ui/dropdown-menu";

import { NotificationBell } from "@/components/layout/notification-bell";
import { useAuthStore } from "@/store/use-auth-store";
import { APP_ROUTES } from "@/lib/routes";

const getInitials = (name?: string) => {
  if (!name) return "U";
  return name
    .split(" ")
    .map((n) => n[0])
    .join("")
    .toUpperCase()
    .slice(0, 2);
};

export const Header = () => {
  const router = useRouter();
  const pathname = usePathname();

  const [sheetOpen, setSheetOpen] = useState(false);

  const user = useAuthStore((state) => state.user);
  const logout = useAuthStore((state) => state.logout);

  useEffect(() => {
    setSheetOpen(false);
  }, [pathname]);

  const handleLogout = () => {
    logout();
    router.push(APP_ROUTES.LOGIN);
  };

  return (
    <header className="flex items-center justify-between px-4 border-b h-16 bg-white shadow-sm shrink-0 sticky top-0 z-30">

      <div className="flex items-center">
        <div className="md:hidden mr-2">
          <Sheet open={sheetOpen} onOpenChange={setSheetOpen}>
            <SheetTrigger asChild>
              <Button variant="ghost" size="icon" className="text-gray-600">
                <Menu className="h-6 w-6" />
              </Button>
            </SheetTrigger>

            <SheetContent side="left" className="p-0 bg-[#111827] text-white border-r-gray-800 w-[280px]">
              <div className="sr-only">
                <SheetTitle>Navigation Menu</SheetTitle>
                <SheetDescription>In-app navigation links</SheetDescription>
              </div>

              <Sidebar />
            </SheetContent>
          </Sheet>
        </div>
      </div>

      <div className="flex items-center gap-3">

        <NotificationBell />

        <div className="hidden md:block h-6 w-px bg-gray-200" />

        <div className="hidden md:flex flex-col items-end">
          <span className="text-sm font-semibold text-gray-700 leading-none">
            {user?.fullName || "User"}
          </span>
          <span className="text-[11px] text-gray-500 mt-1">
            {user?.email}
          </span>
        </div>

        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button variant="ghost" className="relative h-9 w-9 rounded-full ring-2 ring-transparent hover:ring-gray-100 p-0 overflow-hidden">
              <Avatar className="h-9 w-9">
                <AvatarImage src={undefined} alt={user?.fullName || "User"} />
                <AvatarFallback className="bg-sky-100 text-sky-600 font-bold">
                  {getInitials(user?.fullName)}
                </AvatarFallback>
              </Avatar>
            </Button>
          </DropdownMenuTrigger>

          <DropdownMenuContent className="w-56" align="end" forceMount>
            <DropdownMenuLabel className="font-normal">
              <div className="flex flex-col space-y-1">
                <p className="text-sm font-medium leading-none">{user?.fullName}</p>
                <p className="text-xs leading-none text-muted-foreground">
                  {user?.email}
                </p>
              </div>
            </DropdownMenuLabel>

            <DropdownMenuSeparator />

            <DropdownMenuItem
              onClick={() => router.push(APP_ROUTES.DASHBOARD.SETTINGS.ROOT)}
              className="cursor-pointer"
            >
              <UserIcon className="mr-2 h-4 w-4" />
              <span>Profile Settings</span>
            </DropdownMenuItem>

            <DropdownMenuSeparator />

            <DropdownMenuItem
              onClick={handleLogout}
              className="text-red-600 cursor-pointer focus:bg-red-50 focus:text-red-700"
            >
              <LogOut className="mr-2 h-4 w-4" />
              <span>Log Out</span>
            </DropdownMenuItem>
          </DropdownMenuContent>
        </DropdownMenu>
      </div>
    </header>
  );
};