import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { OrderService } from '../../../../core/services/order.service';
import { AuthService } from '../../../../core/services/auth.service';
import { Order, Comment } from '../../../../core/models/order.model';

@Component({
  selector: 'app-order-detail',
  templateUrl: './order-detail.component.html',
  styleUrls: ['./order-detail.component.scss']
})
export class OrderDetailComponent implements OnInit {
  order: Order | null = null;
  comments: Comment[] = [];
  commentForm: FormGroup;
  canChangeStatus = false;
  canAssign = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private fb: FormBuilder,
    private orderService: OrderService,
    private authService: AuthService
  ) {
    this.commentForm = this.fb.group({
      content: ['', [Validators.required, Validators.maxLength(2000)]]
    });
  }

  ngOnInit(): void {
    const orderId = this.route.snapshot.paramMap.get('id');
    if (orderId) {
      this.loadOrder(orderId);
      this.loadComments(orderId);
    }
    
    this.canChangeStatus = this.authService.hasAnyRole(['admin', 'supervisor', 'operative']);
    this.canAssign = this.authService.hasAnyRole(['admin', 'supervisor']);
  }

  loadOrder(orderId: string): void {
    this.orderService.getOrderById(orderId).subscribe({
      next: (order) => this.order = order,
      error: (error) => {
        console.error('Error loading order:', error);
        this.router.navigate(['/orders']);
      }
    });
  }

  loadComments(orderId: string): void {
    this.orderService.getComments(orderId).subscribe({
      next: (comments) => this.comments = comments,
      error: (error) => console.error('Error loading comments:', error)
    });
  }

  addComment(): void {
    if (this.commentForm.valid && this.order) {
      this.orderService.addComment(this.order.id, this.commentForm.value).subscribe({
        next: () => {
          this.commentForm.reset();
          this.loadComments(this.order!.id);
        },
        error: (error) => console.error('Error adding comment:', error)
      });
    }
  }

  updateStatus(newStatus: string): void {
    if (this.order) {
      this.orderService.updateOrderStatus(this.order.id, { status: newStatus }).subscribe({
        next: () => this.loadOrder(this.order!.id),
        error: (error) => console.error('Error updating status:', error)
      });
    }
  }

  goBack(): void {
    this.router.navigate(['/orders']);
  }
}
