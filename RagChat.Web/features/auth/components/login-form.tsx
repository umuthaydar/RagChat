"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter } from "next/navigation";
import { AxiosError } from "axios";
import { Loader2 } from "lucide-react";
import { toast } from "sonner";

import { UserDto } from "@/types/api-types";
import { loginSchema, LoginSchemaType } from "../types/schema";

import { useAuthActions } from "@/store/use-auth-store";
import { authService } from "../api/auth-service";
import { APP_ROUTES } from "@/lib/routes";

import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from "@/components/ui/form";
import { Card, CardContent } from "@/components/ui/card";

interface BackendErrorResponse {
    code: string;
    message: string;
    fields?: Record<string, string[]> | null;
}

export default function LoginForm() {
  const router = useRouter();
  const { setAuth } = useAuthActions();
  const [isLoading, setIsLoading] = useState(false);

  const form = useForm<LoginSchemaType>({
    resolver: zodResolver(loginSchema),
    defaultValues: {
      email: "",
      password: "",
    },
  });

  async function onSubmit(values: LoginSchemaType) {
    setIsLoading(true);

    try {
      const response = await authService.login({
        email: values.email,
        password: values.password
      });

      const userForStore: UserDto = {
        id: response.userId,
        email: response.email,
        fullName: response.fullName
      };

      setAuth(
        userForStore,
        response.accessToken,
        response.refreshToken
      );

      toast.success("Login Successful", {
        description: "Redirecting...",
      });

      router.push(APP_ROUTES.DASHBOARD.CHAT);

    } catch (error) {
      console.error("Login Error:", error);
      
      const axiosError = error as AxiosError<BackendErrorResponse>;
      const errorData = axiosError.response?.data;

      let errorMessage = "Could not connect to the server.";
      
      if (errorData?.message) {
        errorMessage = errorData.message;
      } else if (errorData?.code) {
        errorMessage = `Error Code: ${errorData.code}`;
      }

      toast.error("Login Failed", {
        description: errorMessage,
        duration: 5000,
      });

    } finally {
      setIsLoading(false);
    }
  }

  return (
    <Card className="shadow-lg border-gray-200">
      <CardContent className="pt-6">
        <Form {...form}>
          <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4">

            <FormField
              control={form.control}
              name="email"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Email Address</FormLabel>
                  <FormControl>
                    <Input 
                      placeholder="name@company.com" 
                      {...field} 
                      disabled={isLoading} 
                      className="h-11"
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />

            <FormField
              control={form.control}
              name="password"
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Password</FormLabel>
                  <FormControl>
                    <Input 
                      type="password" 
                      placeholder="••••••" 
                      {...field} 
                      disabled={isLoading} 
                      className="h-11"
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />

            <Button type="submit" className="w-full h-11 text-base mt-2" disabled={isLoading}>
              {isLoading ? (
                <>
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                  Logging in...
                </>
              ) : (
                "Sign In"
              )}
            </Button>
          </form>
        </Form>
      </CardContent>
    </Card>
  );
}