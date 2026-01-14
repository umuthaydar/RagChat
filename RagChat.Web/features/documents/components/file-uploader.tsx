"use client";

import { useCallback } from "react";
import { useDropzone, FileRejection } from "react-dropzone";
import { UploadCloud } from "lucide-react";
import { cn } from "@/lib/utils";
import { toast } from "sonner";

interface FileUploaderProps {
  onUpload: (files: File[]) => void;
  isUploading: boolean;
}

const MAX_SIZE = 10 * 1024 * 1024;

export const FileUploader = ({ onUpload, isUploading }: FileUploaderProps) => {
  const onDrop = useCallback((acceptedFiles: File[], fileRejections: FileRejection[]) => {
    if (fileRejections.length > 0) {
      fileRejections.forEach(({ file, errors }) => {
        if (errors[0]?.code === 'file-too-large') {
          toast.error(`${file.name} is too large. Max size is 10MB.`);
        } else {
          toast.error(`${file.name} could not be uploaded. Please check the file format.`);
        }
      });
    }

    if (acceptedFiles.length > 0) {
      onUpload(acceptedFiles);
    }
  }, [onUpload]);

  const { getRootProps, getInputProps, isDragActive } = useDropzone({
    onDrop,
    accept: {
      'application/pdf': ['.pdf'],
      'application/vnd.openxmlformats-officedocument.wordprocessingml.document': ['.docx'],
      'text/plain': ['.txt'],
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet': ['.xlsx']
    },
    disabled: isUploading,
    maxSize: MAX_SIZE,
    maxFiles: 5
  });

  return (
    <div
      {...getRootProps()}
      className={cn(
        "border-2 border-dashed rounded-xl p-8 transition-all cursor-pointer flex flex-col items-center justify-center gap-4 text-center bg-white",
        isDragActive ? "border-primary bg-primary/5 scale-[0.99]" : "border-gray-200 hover:border-primary/50 hover:bg-gray-50",
        isUploading && "opacity-50 pointer-events-none cursor-not-allowed"
      )}
    >
      <input {...getInputProps()} />
      <div className="p-3 bg-blue-50 rounded-full">
        <UploadCloud className="h-8 w-8 text-blue-500" />
      </div>
      <div>
        <p className="font-semibold text-lg text-gray-700">
          {isDragActive ? "Drop files here" : "Click to upload or drag and drop"}
        </p>
        <p className="text-sm text-gray-500 mt-1">
          Max 10MB (PDF, DOCX, XLSX, TXT)
        </p>
      </div>
    </div>
  );
};