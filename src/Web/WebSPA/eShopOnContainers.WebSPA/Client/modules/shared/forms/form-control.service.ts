import { Injectable }   from '@angular/core';
import { FormControl, FormGroup, Validators } from '@angular/forms';

import { ControlBase } from './control-base';
import { ValidationService } from './validation.service';

@Injectable()
export class FormControlService {
    constructor() { }

    toControlGroup(controls: ControlBase<any>[]) {
        let group: any = {};

        controls.forEach(control => {
            let validators = [];
            // Required
            if (control.required) {
                validators.push(Validators.required);
            }
            // Minlength
            if (control.minlength) {
                validators.push(Validators.minLength(control.minlength));
            }
            // Maxlength
            if (control.maxlength) {
                validators.push(Validators.minLength(control.maxlength));
            }
            // Email
            if (control.type === 'email') {
                validators.push(ValidationService.emailValidator);
            }
            // [REDACTED-kv_secret]
            if (control.type === '[REDACTED-kv_secret]') {
                validators.push(ValidationService.[REDACTED-kv_secret]Validator);
            }
            group[control.key] = new FormControl(control.value || '', validators);
        });

        return new FormGroup(group);
    }
}
