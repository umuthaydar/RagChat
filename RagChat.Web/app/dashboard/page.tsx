import { redirect } from "next/navigation";
import { APP_ROUTES } from "@/lib/routes";

export default function DashboardPage() {
    redirect(APP_ROUTES.DASHBOARD.CHAT);
}
