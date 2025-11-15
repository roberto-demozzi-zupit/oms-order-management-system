export interface Order {
  id: string;
  description: string;
  createDate: Date;
  dueDate?: Date;
  status: string;
  assignedToUserId?: string;
  comments: Comment[];
}

export interface CreateOrderRequest {
  description: string;
  dueDate?: Date;
}

export interface UpdateOrderRequest {
  description?: string;
  dueDate?: Date;
  status?: string;
}

export interface AssignOrderRequest {
  assignedToUserId: string;
}

export interface UpdateOrderStatusRequest {
  status: string;
}

export interface Comment {
  id: string;
  content: string;
  createDate: Date;
  createdBy: string;
  orderId: string;
}

export interface CreateCommentRequest {
  content: string;
}
