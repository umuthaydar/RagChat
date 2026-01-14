export enum WorkspaceRole {
    Owner = 1,
    Admin = 2,
    KnowledgeManager = 3,
    Member = 4,
    Viewer = 5
}

export enum DocumentStatus {
    Pending = 1,
    Completed = 2,
    Failed = 3
}

export enum DocumentType {
    Unknown = 0,
    Pdf = 1,
    Word = 2,
    Excel = 3,
    Text = 4
}

export enum MessageSender {
    User = 1,
    Assistant = 2
}